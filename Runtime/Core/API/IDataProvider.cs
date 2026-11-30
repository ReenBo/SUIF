using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace SUIF.API
{
    public enum DataRetentionMode : byte
    {
        RetainAsset,
        ReleaseSourceAfterExtract
    }

    public interface IDtoSource<out TDto>
    {
        TDto CreateDto();
    }

    public interface IDataLease<out TDto> : IDisposable
    {
        string Key { get; }
        TDto Data { get; }
        bool IsReleased { get; }
    }

    public interface IDataProvider : IDisposable
    {
        UniTask<IDataLease<TDto>> AcquireAsync<TAsset, TDto>(
            string key,
            DataRetentionMode retentionMode = DataRetentionMode.RetainAsset,
            CancellationToken ct = default)
            where TAsset : UnityEngine.Object, IDtoSource<TDto>;

        UniTask<IDataLease<TDto>> AcquireAsync<TAsset, TDto>(
            string key,
            Func<TAsset, TDto> projector,
            DataRetentionMode retentionMode = DataRetentionMode.RetainAsset,
            CancellationToken ct = default)
            where TAsset : UnityEngine.Object;

        bool TryGetLoaded<TDto>(string key, out TDto data);
        int GetRefCount(string key);
        void ReleaseAll();
    }
}
