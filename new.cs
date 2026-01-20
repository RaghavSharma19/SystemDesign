using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace DoxelQuesitonImportant121
{
    public class ExpiringDictionary<TKey,TValue> : IDisposable
    {
        private ConcurrentDictionary<TKey,(TValue Value, DateTime Expiry) > _cache = new();
        private readonly TimeSpan _ttl;
        private readonly PeriodicTimer _timer;
        private CancellationTokenSource _cts;
        public ExpiringDictionary(TimeSpan ttl , TimeSpan cleanUpInterval)
        {
            _ttl = ttl;
            _timer = new PeriodicTimer(cleanUpInterval);
            _ = CleanUpAsync();
        }

        public async Task CleanUpAsync()
        {
            try
            {
                while(await _timer.WaitForNextTickAsync(_cts.Token))
                {
                    CleanUpExpired();   
                }               
            }
            catch(OperationCanceledException)
            {
                
            }
        }

        private void CleanUpExpired()
        {
            var now = DateTime.UtcNow;

            foreach(var pair in _cache)
            {
                if(pair.Value.Expiry < now )
                {
                    _cache.TryRemove(pair.Key , out _);
                }
            }
        }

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

        public void Dispose()
        {
            _cts.Cancel();
            _cts.Dispose();
            _timer.Dispose();
        }
    }


    public class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }

    public int Area() => Width * Height;
}

public class Square : Rectangle
{
    public override int Width
    {
        set { base.Width = value; base.Height = value; }
    }

    public override int Height
    {
        set { base.Height = value; base.Width = value; }
    }
}
    public class Employee
    {
        public int Id { get; set ;}
        public int DepartmentId {get; set; }

        public string Name {get; set ; }
    }
    public class Department
    {

      public int Id { get; set ;}

        public string DeptName {get; set ; }
    }

    public class Program
    {
            public static async Task Main2323(string[] args)
            {
            var employees2 = new List<Employee> {
                new Employee{Id=1, Name="Raghav", DepartmentId=1},
                new Employee{Id=2, Name="Aman", DepartmentId=2},
                new Employee{Id=3, Name="Ankit", DepartmentId=5} // dept missing
            };

            var departments = new List<Department> {
                new Department{Id=1, DeptName="IT"},
                new Department{Id=2, DeptName="HR"},
            };


            var query = from emp in employees2
                        join dept in departments
                        on emp.DepartmentId equals dept.Id
                        into empDept // Group join
                        // from d in empDept.DefaultIfEmpty()  // Left join
                         select $"{emp.Name}";

            foreach (var item in query)
                Console.WriteLine(item);

        }
    }
}
