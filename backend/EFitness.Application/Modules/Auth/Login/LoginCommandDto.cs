using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Auth.Login
{
    public sealed class LoginCommandDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTime ExpiresAtUtc { get; set; }
        public UserInfoDto User { get; set; } = null!;
    }

    public sealed class UserInfoDto
    {
        public int UserId { get; set; }
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int? MemberId { get; set; }
        public int? TrainerId { get; set; }
        public int? AdminId { get; set; }
    }
}
