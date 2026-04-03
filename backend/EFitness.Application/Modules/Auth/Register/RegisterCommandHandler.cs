using EFitness.Application.Abstractions.Security;
using EFitness.Application.Modules.Auth.Login;
using EFitness.Domain.Entities.Core;

namespace EFitness.Application.Modules.Auth.Register
{
    public sealed class RegisterCommandHandler(IAppDbContext ctx, IJwtTokenService jwt, IPasswordHasher<UserEntity> hasher, IRecaptchaValidator recaptcha) : IRequestHandler<RegisterCommand, LoginCommandDto>
    {
        public async Task<LoginCommandDto> Handle(RegisterCommand request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.RecaptchaToken))
            {
                throw new BusinessRuleException("recaptcha_required", "reCAPTCHA is required for registration.");
            }

            await recaptcha.ValidateAsync(request.RecaptchaToken, "register", ct);

            var email = request.Email.Trim().ToLowerInvariant();

            var exists = await ctx.Users
                .AnyAsync(x => x.Email.ToLower() == email, ct);

            if (exists)
                throw new ConflictException("Email already exists.");

            var memberRole = await ctx.Roles
                .FirstOrDefaultAsync(x => x.Name == "Member", ct)
                ?? throw new NotFoundException("Member role not found. Please seed roles.");

            var user = new UserEntity
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = email,
                RegisteredAt = DateTime.UtcNow,
                IsActive = true,
                RoleId = memberRole.RoleId,
                Role = memberRole,
                TokenVersion = 0
            };

            user.PasswordHash = hasher.HashPassword(user, request.Password);

            ctx.Users.Add(user);
            await ctx.SaveChangesAsync(ct);

            var member = new MemberEntity
            {
                UserId = user.UserId,
                JoinedAt = DateTime.UtcNow,
                TrainingGoal = "General fitness"
            };

            ctx.Members.Add(member);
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
                    Role = memberRole.Name,
                    MemberId = member.MemberId,
                    TrainerId = null,
                    AdminId = null
                }
            };
        }
    }
}