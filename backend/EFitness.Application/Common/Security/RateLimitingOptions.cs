using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Common.Security
{
    public sealed class RateLimitingOptions
    {
        public int GlobalLimit { get; init; }
        public int GlobalWindowSeconds { get; init; }

        public List<RateLimitRule> Rules { get; init; } = new();
    }
}
