using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace SUIF.Addressables
{
    public sealed class AddressablesDataProvider : IDataProvider
    {
        private sealed class CacheEntry
        {
            public AsyncOperationHandle Handle;
            public object CachedDto;
            public DataRetentionMode RetentionMode;
            public int RefCount;
            public int PendingWaiters;
            public bool IsLoaded;
            public bool IsLoading;
            public UniTask LoadingTask;
        }

        private sealed class DataLease<TDto> : IDataLease<TDto>
        {
            private readonly AddressablesDataProvider _owner;
            private readonly string _key;
            private readonly TDto _data;
            private readonly int _epoch;
            private bool _released;

            public string Key => _key;
            public TDto Data => _data;
            public bool IsReleased => _released || _owner._disposed || _owner._epoch != _epoch;

            public DataLease(AddressablesDataProvider owner, string key, TDto data, int epoch)
            {
                _owner = owner;
                _key = key;
                _data = data;
                _epoch = epoch;
            }

            public void Dispose()
            {
                if (_released)
                {
                    return;
                }

                _released = true;
                _owner.ReleaseInternal(_key, _epoch);
            }
        }

        private readonly Dictionary<string, CacheEntry> _entries = new(StringComparer.Ordinal);
        private int _epoch;
        private bool _disposed;

        public UniTask<IDataLease<TDto>> AcquireAsync<TAsset, TDto>(
            string key,
            DataRetentionMode retentionMode = DataRetentionMode.RetainAsset,
            CancellationToken ct = default)
            where TAsset : UnityEngine.Object, IDtoSource<TDto>
        {
            return AcquireAsync<TAsset, TDto>(key, static asset => asset.CreateDto(), retentionMode, ct);
        }

        public async UniTask<IDataLease<TDto>> AcquireAsync<TAsset, TDto>(
            string key,
            Func<TAsset, TDto> projector,
            DataRetentionMode retentionMode = DataRetentionMode.RetainAsset,
            CancellationToken ct = default)
            where TAsset : UnityEngine.Object
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(AddressablesDataProvider));
            }

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("Addressables key cannot be null or empty.", nameof(key));
            }

            if (projector == null)
            {
                throw new ArgumentNullException(nameof(projector));
            }

            ct.ThrowIfCancellationRequested();
            int acquireEpoch = _epoch;

            if (_entries.TryGetValue(key, out var existing))
            {
                if (existing.IsLoaded)
                {
                    existing.RefCount++;
                    return new DataLease<TDto>(this, key, (TDto)existing.CachedDto, acquireEpoch);
                }

                if (existing.IsLoading)
                {
                    existing.PendingWaiters++;
                    try
                    {
                        await existing.LoadingTask.AttachExternalCancellation(ct);
                        if (_disposed || acquireEpoch != _epoch)
                        {
                            throw new OperationCanceledException(ct);
                        }

                        existing.RefCount++;
                        return new DataLease<TDto>(this, key, (TDto)existing.CachedDto, acquireEpoch);
                    }
                    finally
                    {
                        existing.PendingWaiters--;
                        CleanupIfUnused(key, existing);
                    }
                }
            }

            var entry = new CacheEntry
            {
                RetentionMode = retentionMode,
                IsLoading = true,
                PendingWaiters = 1
            };
            _entries[key] = entry;

            var handle = UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<TAsset>(key);
            entry.Handle = handle;

            var sharedLoadTask = LoadAndProjectAsync(key, entry, handle, projector, retentionMode).Preserve();
            entry.LoadingTask = sharedLoadTask;

            try
            {
                await sharedLoadTask.AttachExternalCancellation(ct);
                if (_disposed || acquireEpoch != _epoch)
                {
                    throw new OperationCanceledException(ct);
                }

                entry.RefCount++;
                return new DataLease<TDto>(this, key, (TDto)entry.CachedDto, acquireEpoch);
            }
            finally
            {
                entry.PendingWaiters--;
                CleanupIfUnused(key, entry);
            }
        }

        public bool TryGetLoaded<TDto>(string key, out TDto data)
        {
            if (!_disposed &&
                !string.IsNullOrEmpty(key) &&
                _entries.TryGetValue(key, out var entry) &&
                entry.IsLoaded &&
                entry.CachedDto is TDto typed)
            {
                data = typed;
                return true;
            }

            data = default;
            return false;
        }

        public int GetRefCount(string key)
        {
            if (!_disposed && !string.IsNullOrEmpty(key) && _entries.TryGetValue(key, out var entry))
            {
                return entry.RefCount;
            }

            return 0;
        }

        public void ReleaseAll()
        {
            _epoch++;
            foreach (var pair in _entries)
            {
                ReleaseHandleIfValid(pair.Value);
            }

            _entries.Clear();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            ReleaseAll();
        }

        private async UniTask LoadAndProjectAsync<TAsset, TDto>(
            string key,
            CacheEntry entry,
            AsyncOperationHandle<TAsset> handle,
            Func<TAsset, TDto> projector,
            DataRetentionMode retentionMode)
            where TAsset : UnityEngine.Object
        {
            try
            {
                var asset = await handle.Task.AsUniTask();
                if (asset == null)
                {
                    throw new InvalidOperationException($"Addressables returned null asset for key '{key}'.");
                }

                entry.CachedDto = projector(asset);
                entry.IsLoaded = true;
                entry.IsLoading = false;

                if (retentionMode == DataRetentionMode.ReleaseSourceAfterExtract)
                {
                    ReleaseHandleIfValid(entry);
                }
            }
            catch
            {
                entry.IsLoading = false;
                entry.IsLoaded = false;
                ReleaseHandleIfValid(entry);
                if (_entries.TryGetValue(key, out var current) && ReferenceEquals(current, entry))
                {
                    _entries.Remove(key);
                }

                throw;
            }
        }

        private void ReleaseInternal(string key, int leaseEpoch)
        {
            if (_disposed || leaseEpoch != _epoch)
            {
                return;
            }

            if (!_entries.TryGetValue(key, out var entry))
            {
                return;
            }

            if (entry.RefCount > 0)
            {
                entry.RefCount--;
            }

            CleanupIfUnused(key, entry);
        }

        private void CleanupIfUnused(string key, CacheEntry entry)
        {
            if (entry.RefCount > 0 || entry.PendingWaiters > 0 || entry.IsLoading)
            {
                return;
            }

            ReleaseHandleIfValid(entry);
            entry.CachedDto = null;
            entry.IsLoaded = false;
            if (_entries.TryGetValue(key, out var current) && ReferenceEquals(current, entry))
            {
                _entries.Remove(key);
            }
        }

        private static void ReleaseHandleIfValid(CacheEntry entry)
        {
            if (entry.Handle.IsValid())
            {
                UnityEngine.AddressableAssets.Addressables.Release(entry.Handle);
                entry.Handle = default;
            }
        }
    }
}
