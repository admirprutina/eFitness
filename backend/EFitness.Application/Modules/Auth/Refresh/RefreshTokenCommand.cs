using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Auth.Refresh
{
    public sealed class RefreshTokenCommand : IRequest<RefreshTokenCommandDto>
    {
        public string RefreshToken { get; init; } = null!;
        public string? Fingerprint { get; init; }
    }
}
