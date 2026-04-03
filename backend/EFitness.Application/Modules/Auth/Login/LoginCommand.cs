using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Auth.Login
{
    public sealed class LoginCommand : IRequest<LoginCommandDto>
    {
        public string Email { get; init; } = null!;
        public string Password { get; init; } = null!;
        public string? Fingerprint { get; init; }
        public string? RecaptchaToken { get; init; }
    }
}
