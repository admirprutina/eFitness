using EFitness.Application.Abstractions.Security;
using EFitness.Domain.Entities.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EFitness.Application.Modules.Auth.Login
{
    public sealed class LoginCommandHandler(IAppDbContext ctx, IJwtTokenService jwt, IPasswordHasher<UserEntity> hasher, IRecaptchaValidator recaptcha)  : IRequestHandler<LoginCommand, LoginCommandDto>
    {
        public async Task<LoginCommandDto> Handle(LoginCommand request, CancellationToken ct)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var user = await ctx.Users
                .Include(x => x.Role)
                .Include(x => x.Member)
                .Include(x => x.Trainer)
                .Include(x => x.Admin)
                .FirstOrDefaultAsync(x =>x.Email.ToLower() == email && x.IsActive, ct)
                ?? throw new NotFoundException("User not found.");

            var requireRecaptcha = user.FailedLoginAttempts >= 3;

            if (requireRecaptcha)
            {
                if (string.IsNullOrWhiteSpace(request.RecaptchaToken))
                {
                    throw new BusinessRuleException(
                        "recaptcha_required",
                        "reCAPTCHA is required after multiple failed login attempts.");
                }

                await recaptcha.ValidateAsync(request.RecaptchaToken, "login", ct);
            }

            var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verify == PasswordVerificationResult.Failed){
                user.FailedLoginAttempts++;
                await ctx.SaveChangesAsync(ct);
                throw new ConflictException("Wrong credentials.");
            }

            if (user.FailedLoginAttempts != 0)
            {
                user.FailedLoginAttempts = 0;
            }

            await ctx.SaveChangesAsync(ct);

            var tokens = jwt.IssueTokens(user);

            
            ctx.RefreshTokens.Add(new RefreshTokenEntity
            {
                TokenHash = tokens.RefreshTokenHash,
                ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
                UserId = user.UserId,
                Fingerprint = request.Fingerprint
            });

            await ctx.SaveChangesAsync(ct);

            return new LoginCommandDto
            {
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshTokenRaw,
                ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
                User = new UserInfoDto
                {
                    UserId = user.UserId,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = user.Role.Name,
                    MemberId = user.Member?.MemberId,
                    TrainerId = user.Trainer?.TrainerId,
                    AdminId = user.Admin?.AdminId
                }
            };
        }
    }
}
