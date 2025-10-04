using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Caching
{
    internal class CacheItem
    {
        public object Value { get; set; }
        public DateTime? ExpiryUtc { get; set; }
    }

    public static class CacheHelper
    {
        private static readonly ConcurrentDictionary<string, CacheItem> _cache = new ConcurrentDictionary<string, CacheItem>();

        // 5 minute cache
        public static T Cached<T>(string key, Func<T> factory, int minutes = 5)
        {
            if (_cache.TryGetValue(key, out var existing))
            {
                if (!existing.ExpiryUtc.HasValue || existing.ExpiryUtc > DateTime.UtcNow)
                    return (T)existing.Value;
                _cache.TryRemove(key, out _);
            }

            var data = factory();
            var item = new CacheItem { Value = data, ExpiryUtc = DateTime.UtcNow.AddMinutes(minutes) };
            _cache[key] = item;
            return data;
        }

        // Cache until removed
        public static T CachedLong<T>(string key, Func<T> factory)
        {
            if (_cache.TryGetValue(key, out var existing))
                return (T)existing.Value;

            var data = factory();
            var item = new CacheItem { Value = data, ExpiryUtc = null };
            _cache[key] = item;
            return data;
        }

        public static void Remove(string key) => _cache.TryRemove(key, out _);
    }
}