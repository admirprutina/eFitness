using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Abstractions;
using EFitness.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Auth.Refresh;

public sealed class RefreshTokenCommandHandler(
    IAppDbContext ctx,
    IJwtTokenService jwt,
    TimeProvider timeProvider)
    : IRequestHandler<RefreshTokenCommand, RefreshTokenCommandDto>
{
    public async Task<RefreshTokenCommandDto> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        // 1) Hash the incoming refresh token
        var incomingHash = jwt.HashRefreshToken(request.RefreshToken);

        // 2) Load refresh token + user (tracking enabled)
        var rt = await ctx.RefreshTokens
            .Include(x => x.User)
                .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(x =>
                x.TokenHash == incomingHash &&
                !x.IsRevoked &&
                !x.IsDeleted,
                ct);

        // 3) Check existence and expiration
        if (rt is null || rt.ExpiresAtUtc <= nowUtc)
            throw new ConflictException("Refresh token is invalid or expired.");

        // 4) Optional fingerprint validation
        if (rt.Fingerprint is not null &&
            request.Fingerprint is not null &&
            rt.Fingerprint != request.Fingerprint)
        {
            throw new ConflictException("Invalid device fingerprint.");
        }

        var user = rt.User;

        if (user is null || !user.IsActive)
            throw new ConflictException("User account is disabled.");

        // 5) ROTATE: revoke old refresh token
        rt.IsRevoked = true;
        rt.RevokedAtUtc = nowUtc;

        // 6) Issue new token pair
        var pair = jwt.IssueTokens(user);

        // 7) Save new hashed refresh token
        ctx.RefreshTokens.Add(new RefreshTokenEntity
        {
            TokenHash = pair.RefreshTokenHash,
            ExpiresAtUtc = pair.RefreshTokenExpiresAtUtc,
            UserId = user.UserId,
            Fingerprint = request.Fingerprint
        });

        await ctx.SaveChangesAsync(ct);

        // 8) Return raw refresh token + access token
        return new RefreshTokenCommandDto
        {
            AccessToken = pair.AccessToken,
            AccessTokenExpiresAtUtc = pair.AccessTokenExpiresAtUtc,
            RefreshToken = pair.RefreshTokenRaw,
            RefreshTokenExpiresAtUtc = pair.RefreshTokenExpiresAtUtc
        };
    }
}
