using System;
using System.Collections.Generic;

namespace SUIF.Common
{
    public sealed class ReadOnlyCatalogCache<TKey, TDto>
    {
        private readonly TKey[] _keys;
        private readonly TDto[] _items;
        private readonly Dictionary<TKey, int> _indexByKey;

        public int Count => _items.Length;
        public ReadOnlySpan<TDto> AsSpan() => _items;
        public ReadOnlySpan<TKey> KeysAsSpan() => _keys;
        public TDto this[int index] => _items[index];

        public ReadOnlyCatalogCache(
            IReadOnlyDictionary<TKey, TDto> source,
            IEqualityComparer<TKey> comparer = null)
        {
            if (source == null || source.Count == 0)
            {
                _keys = Array.Empty<TKey>();
                _items = Array.Empty<TDto>();
                _indexByKey = new Dictionary<TKey, int>(0, comparer);
                return;
            }

            int count = source.Count;
            _keys = new TKey[count];
            _items = new TDto[count];
            _indexByKey = new Dictionary<TKey, int>(count, comparer);

            int index = 0;
            foreach (var pair in source)
            {
                _keys[index] = pair.Key;
                _items[index] = pair.Value;
                _indexByKey[pair.Key] = index;
                index++;
            }
        }

        public ReadOnlyCatalogCache(
            TKey[] keys,
            TDto[] items,
            IEqualityComparer<TKey> comparer = null)
        {
            if (keys == null) throw new ArgumentNullException(nameof(keys));
            if (items == null) throw new ArgumentNullException(nameof(items));
            if (keys.Length != items.Length)
            {
                throw new ArgumentException("Keys and items length must match.");
            }

            _keys = keys;
            _items = items;
            _indexByKey = new Dictionary<TKey, int>(keys.Length, comparer);
            for (int i = 0; i < keys.Length; i++)
            {
                _indexByKey[keys[i]] = i;
            }
        }

        public static ReadOnlyCatalogCache<TKey, TDto> FromDictionary<TEntry>(
            Dictionary<TKey, TEntry> source,
            Func<TKey, TEntry, TDto> projector,
            IEqualityComparer<TKey> comparer = null)
        {
            if (projector == null) throw new ArgumentNullException(nameof(projector));
            if (source == null || source.Count == 0)
            {
                return new ReadOnlyCatalogCache<TKey, TDto>(
                    Array.Empty<TKey>(),
                    Array.Empty<TDto>(),
                    comparer);
            }

            int count = source.Count;
            var keys = new TKey[count];
            var items = new TDto[count];
            int index = 0;
            foreach (var pair in source)
            {
                keys[index] = pair.Key;
                items[index] = projector(pair.Key, pair.Value);
                index++;
            }

            return new ReadOnlyCatalogCache<TKey, TDto>(keys, items, comparer);
        }

        public TKey GetKey(int index)
        {
            return _keys[index];
        }

        public bool TryGet(TKey key, out TDto value)
        {
            if (key != null && _indexByKey.TryGetValue(key, out int index))
            {
                value = _items[index];
                return true;
            }

            value = default;
            return false;
        }

        public bool TryGetIndex(TKey key, out int index)
        {
            if (key != null)
            {
                return _indexByKey.TryGetValue(key, out index);
            }

            index = -1;
            return false;
        }
    }
}
