using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Common.Security
{
    public sealed class RateLimitRule
    {
        public string Endpoint { get; init; } = default!;
        public int Limit { get; init; }
        public int WindowSeconds { get; init; }
    }
}
