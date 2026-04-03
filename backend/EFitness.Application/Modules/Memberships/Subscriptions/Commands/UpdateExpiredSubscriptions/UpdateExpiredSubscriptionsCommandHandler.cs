using EFitness.Application.Abstractions;
using EFitness.Domain.Entities.Memberships;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Commands.UpdateExpiredSubscriptions
{
    public sealed class UpdateExpiredSubscriptionsCommandHandler(IAppDbContext ctx)
        : IRequestHandler<UpdateExpiredSubscriptionsCommand, UpdateExpiredSubscriptionsCommandDto>
    {
        public async Task<UpdateExpiredSubscriptionsCommandDto> Handle(UpdateExpiredSubscriptionsCommand request, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            var expiredSubscriptions = await ctx.Subscriptions
                .Where(s => s.Status == "active" && s.EndDate < now)
                .ToListAsync(ct);

            var now2 = now;
            foreach (var subscription in expiredSubscriptions)
            {
                subscription.Status = "expired";
                ctx.SubscriptionActivities.Add(new SubscriptionActivityEntity
                {
                    SubscriptionId = subscription.SubscriptionId,
                    MemberId = subscription.MemberId,
                    ActivityType = "expired",
                    Description = "Subscription expired.",
                    OccurredAt = now2
                });
            }

            await ctx.SaveChangesAsync(ct);

            return new UpdateExpiredSubscriptionsCommandDto(expiredSubscriptions.Count);
        }
    }
}
