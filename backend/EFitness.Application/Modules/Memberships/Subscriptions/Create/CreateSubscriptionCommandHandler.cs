using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Modules.Memberships.Subscriptions.Services;
using EFitness.Domain.Entities;
using EFitness.Domain.Entities.Memberships;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Create
{
    public sealed class CreateSubscriptionCommandHandler(
        IAppDbContext ctx,
        IStripeCustomerService stripeCustomerService) : IRequestHandler<CreateSubscriptionCommand, CreateSubscriptionCommandDto>
    {
        public async Task<CreateSubscriptionCommandDto> Handle(CreateSubscriptionCommand request, CancellationToken ct)
        {
            var member = await ctx.Members
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.MemberId == request.MemberId, ct)
                ?? throw new NotFoundException("Member not found.");

            var membership = await ctx.Memberships.FirstOrDefaultAsync(m => m.MembershipId == request.MembershipId, ct)
                ?? throw new NotFoundException("Membership not found.");

            var existingSubscription = await ctx.Subscriptions
                .FirstOrDefaultAsync(s => s.MemberId == request.MemberId && 
                                         s.MembershipId == request.MembershipId &&
                                         s.Status == "active", ct);

            if (existingSubscription != null)
            {
                throw new ConflictException("Member already has an active subscription for this membership.");
            }

            var startDate = DateTime.UtcNow;
            var endDate = request.SubscriptionType.ToLower() == "weekly" 
                ? startDate.AddDays(7)
                : startDate.AddDays(30);

            var amount = CalculateAmount(membership.Price, request.SubscriptionType);

            var stripeCustomerId = await stripeCustomerService.CreateCustomerAsync(
                member.User.Email,
                $"{member.User.FirstName} {member.User.LastName}",
                new Dictionary<string, string>
                {
                    { "MemberId", member.MemberId.ToString() },
                    { "UserId", member.UserId.ToString() }
                },
                ct);

            var subscription = new SubscriptionEntity
            {
                MemberId = request.MemberId,
                MembershipId = request.MembershipId,
                StartDate = startDate,
                EndDate = endDate,
                Status = "active"
            };

            ctx.Subscriptions.Add(subscription);
            await ctx.SaveChangesAsync(ct);

            ctx.SubscriptionActivities.Add(new SubscriptionActivityEntity
            {
                SubscriptionId = subscription.SubscriptionId,
                MemberId = subscription.MemberId,
                ActivityType = "created",
                Description = $"Subscription created for {membership.Name}.",
                OccurredAt = DateTime.UtcNow
            });
            await ctx.SaveChangesAsync(ct);

            return new CreateSubscriptionCommandDto(
                subscription.SubscriptionId,
                subscription.MemberId,
                subscription.MembershipId,
                request.SubscriptionType,
                subscription.StartDate,
                subscription.EndDate,
                subscription.Status,
                amount,
                null, // StripeSubscriptionId will be set after payment
                stripeCustomerId); // Return Stripe customer ID
        }

        private decimal CalculateAmount(decimal monthlyPrice, string subscriptionType)
        {
            return subscriptionType.ToLower() == "weekly"
                ? Math.Round(monthlyPrice / 4.33m, 2) // Weekly = Monthly price / 4.33 weeks
                : monthlyPrice; // Monthly = Full monthly price
        }
    }
}
