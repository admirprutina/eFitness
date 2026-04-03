using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Auth.Logout
{
    public sealed class LogoutCommand : IRequest
    {
        public string RefreshToken { get; init; } = null!;
    }
}
