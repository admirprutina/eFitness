using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EFitness.Application.Abstractions.Security
{
    public interface IRecaptchaValidator
    {
        Task ValidateAsync(string token, string? action = null, CancellationToken ct = default);
    }
}
