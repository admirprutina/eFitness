using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using EFitness.Application.Abstractions.Security;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Infrastructure.Security
{
    public sealed class InMemoryRateLimiter : IRateLimiter
    {
        private readonly ConcurrentDictionary<string, RequestLog> _requests = new();

        public bool TryConsume(string key, int limit, TimeSpan window)
        {
            var now = DateTime.UtcNow;

            var log = _requests.GetOrAdd(key, _ => new RequestLog());

            lock (log.Lock)
            {
                var threshold = now - window;
                log.Timestamps.RemoveAll(t => t <= threshold);

                if (log.Timestamps.Count >= limit)
                    return false;

                log.Timestamps.Add(now);
                return true;
            }
        }

        private sealed class RequestLog
        {
            public List<DateTime> Timestamps { get; } = new();
            public object Lock { get; } = new();
        }
    }
}
