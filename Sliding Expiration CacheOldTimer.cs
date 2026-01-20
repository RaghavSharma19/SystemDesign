using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;

namespace LRU_CACHE_USING_Timer
{
    public class ExpiringDictionary<TKey, TValue>
    {
        private readonly ConcurrentDictionary<TKey, (TValue Value, DateTime Expiry)> _cache = new();
        private readonly Timer _timer;
        public ExpiringDictionary(TimeSpan cleanUpInterval)
        {
            _timer = new Timer(_ => CleanUpExpired(), null, cleanUpInterval, cleanUpInterval);
        }

        public void AddOrUpdate(TKey key, TValue value, TimeSpan ttl)
        {
            var expiry = DateTime.UtcNow.Add(ttl);
            _cache[key] = (value, expiry);
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            if (_cache.TryGetValue(key, out var entry))
            {
                if (entry.Expiry > DateTime.UtcNow)
                {
                    value = entry.Value;
                    return true;
                }
                else
                {
                    _cache.TryRemove(key, out _);
                }
            }

            value = default!;
            return false;
        }

        private void CleanUpExpired()
        {
            var now = DateTime.UtcNow;
            var expiredKeys = _cache.Where(kvp => kvp.Value.Expiry <= now)
                                    .Select(kvp => kvp.Key)
                                    .ToList();

            foreach (var key in expiredKeys)
            {
                _cache.TryRemove(key, out _);
            }
        }
    }

    public class Program
    {
        static void Main788798798798(string[] args)
        {
            Console.WriteLine("Hello world");
            var cache = new ExpiringDictionary<string, string>(TimeSpan.FromSeconds(3));
            cache.AddOrUpdate("session", "active", TimeSpan.FromSeconds(4));
            Thread.Sleep(3000);
            if (cache.TryGetValue("session", out var value))
                Console.WriteLine($"Found: {value}");
            else
                Console.WriteLine("Expired!");
        }
    }
}

