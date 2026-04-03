using EFitness.Application.Modules.Auth.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Auth.Register
{
    public sealed class RegisterCommand : IRequest<LoginCommandDto>
    {
        public string FirstName { get; init; } = null!;
        public string LastName { get; init; } = null!;
        public string Email { get; init; } = null!;
        public string Password { get; init; } = null!;
        public string ConfirmPassword { get; init; } = null!;
        public string? Fingerprint { get; init; }
        public string RecaptchaToken { get; init; } = string.Empty;
    }
}
