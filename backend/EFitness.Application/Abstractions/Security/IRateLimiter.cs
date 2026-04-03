using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Abstractions.Security
{
    public interface IRateLimiter
    {
        bool TryConsume(string key, int limit, TimeSpan window);
    }
}
