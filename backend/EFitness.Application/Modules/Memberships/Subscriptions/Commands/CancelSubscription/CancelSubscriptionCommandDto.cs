namespace EFitness.Application.Modules.Memberships.Subscriptions.Commands.CancelSubscription
{
    public sealed record CancelSubscriptionCommandDto(
        int SubscriptionId,
        string Status,
        string Message);
}
