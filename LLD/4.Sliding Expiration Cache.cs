using System.Collections.Concurrent;

namespace SlidingExpiringCache
{
    public class SlidingExpiringDictionary<TKey, TValue> : IDisposable
    {
        private readonly ConcurrentDictionary<TKey, (TValue Value, DateTime Expiry)> _cache = new();
        private readonly PeriodicTimer _timer;
        private readonly CancellationTokenSource _cts = new();
        private readonly TimeSpan _ttl;
        public SlidingExpiringDictionary(TimeSpan cleanupInterval, TimeSpan ttl)
        {
            _ttl = ttl; // sliding TTL for every access
            _timer = new PeriodicTimer(cleanupInterval);
            _ = StartCleanupLoopAsync();
        }

        /// <summary>
        /// </summary>
        public void AddOrUpdate(TKey key, TValue value)
        {
            var expiry = DateTime.UtcNow.Add(_ttl);
            _cache[key] = (value, expiry);
        }

        /// <summary>
        /// Gets a key. If valid, refreshes its expiration (sliding expiration).
        /// </summary>
        public bool TryGetValue(TKey key, out TValue value)
        {
            value = default!;

            if (!_cache.TryGetValue(key, out var entry))
                return false;

            if (entry.Expiry <= DateTime.UtcNow)
            {
                _cache.TryRemove(key, out _);
                return false;
            }

            // 🔥 Sliding expiration: Refresh TTL on access
            var newExpiry = DateTime.UtcNow.Add(_ttl);
            _cache[key] = (entry.Value, newExpiry);

            value = entry.Value;
            return true;
        }

        /// <summary>
        /// Background cleanup loop.
        /// </summary>
        private async Task StartCleanupLoopAsync()
        {
            try
            {
                while (await _timer.WaitForNextTickAsync(_cts.Token))
                {
                    CleanUpExpired();
                }
            }
            catch (OperationCanceledException)
            {
                // Expected during disposal
            }
        }

        /// <summary>
        /// Remove expired entries.
        /// </summary>
        private void CleanUpExpired()
        {
            var now = DateTime.UtcNow;
            foreach (var pair in _cache)
            {
                if (pair.Value.Expiry <= now)
                {
                    _cache.TryRemove(pair.Key, out _);
                }
            }
        }

        public void Dispose()
        {
            _cts.Cancel();
            _timer.Dispose();
            _cts.Dispose();
        }
    }

    public class Program
    {
        static async Task Main2323()
        {
            var cache = new SlidingExpiringDictionary<string, string>(
                cleanupInterval: TimeSpan.FromSeconds(2),
                ttl: TimeSpan.FromSeconds(5)
            );

            cache.AddOrUpdate("session1", "active");

            await Task.Delay(3000);

            if (cache.TryGetValue("session1", out var val))
                Console.WriteLine($"Accessed: {val} (TTL extended)");
            else
                Console.WriteLine("session1 expired");

            await Task.Delay(4000);

            if (cache.TryGetValue("session1", out var val2))
                Console.WriteLine($"Accessed again: {val2}");
            else
                Console.WriteLine("session1 expired");

            cache.Dispose();
        }
    }
}
