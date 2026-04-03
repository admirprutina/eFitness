using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Abstractions
{
    public sealed class JwtTokenPair
    {
        public string AccessToken { get; init; } = null!;
        public DateTime AccessTokenExpiresAtUtc { get; init; }

        public string RefreshTokenRaw { get; init; } = null!;
        public string RefreshTokenHash { get; init; } = null!;
        public DateTime RefreshTokenExpiresAtUtc { get; init; }
    }

    public interface IJwtTokenService
    {
        JwtTokenPair IssueTokens(UserEntity user);
        string HashRefreshToken(string rawToken);
    }
}
