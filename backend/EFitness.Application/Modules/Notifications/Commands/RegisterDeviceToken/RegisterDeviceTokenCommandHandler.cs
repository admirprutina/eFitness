using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities.Core;

namespace EFitness.Application.Modules.Notifications.Commands.RegisterDeviceToken
{
    public class RegisterDeviceTokenCommandHandler : IRequestHandler<RegisterDeviceTokenCommand>
    {
        private readonly IAppDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;

        public RegisterDeviceTokenCommandHandler(
            IAppDbContext dbContext,
            ICurrentUserService currentUserService)
        {
            _dbContext = dbContext;
            _currentUserService = currentUserService;
        }

        public async Task Handle(RegisterDeviceTokenCommand request, CancellationToken ct)
        {
            var userId = _currentUserService.GetUserId();
            var token = request.Token.Trim();

            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("Device token is required.");

            var existingTokens = await _dbContext.UserDeviceTokens
                .Where(x => x.Token == token)
                .OrderBy(x => x.UserDeviceTokenId)
                .ToListAsync(ct);

            if (existingTokens.Count > 0)
            {
                var tokenToKeep = existingTokens[0];

                tokenToKeep.UserId = userId;
                tokenToKeep.IsActive = true;

                if (existingTokens.Count > 1)
                {
                    _dbContext.UserDeviceTokens.RemoveRange(existingTokens.Skip(1));
                }

                await _dbContext.SaveChangesAsync(ct);
                return;
            }

            var entity = new UserDeviceTokenEntity
            {
                UserId = userId,
                Token = token,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.UserDeviceTokens.Add(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}