using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Domain.Entities.Memberships;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Commands.CancelSubscription
{
    public sealed class CancelSubscriptionCommandHandler(IAppDbContext ctx)
        : IRequestHandler<CancelSubscriptionCommand, CancelSubscriptionCommandDto>
    {
        public async Task<CancelSubscriptionCommandDto> Handle(CancelSubscriptionCommand request, CancellationToken ct)
        {
            var subscription = await ctx.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriptionId == request.SubscriptionId, ct)
                ?? throw new NotFoundException("Subscription not found.");

            if (subscription.Status == "cancelled")
            {
                throw new BusinessRuleException("1", "Subscription is already cancelled.");
            }

            subscription.Status = "cancelled";

            ctx.SubscriptionActivities.Add(new SubscriptionActivityEntity
            {
                SubscriptionId = subscription.SubscriptionId,
                MemberId = subscription.MemberId,
                ActivityType = "cancelled",
                Description = "Subscription was cancelled.",
                OccurredAt = DateTime.UtcNow
            });

            await ctx.SaveChangesAsync(ct);

            return new CancelSubscriptionCommandDto(
                subscription.SubscriptionId,
                subscription.Status,
                "Subscription has been cancelled successfully.");
        }
    }
}
