using EFitness.Application.Common;

namespace EFitness.Application.Modules.Notifications.Queries.GetMyNotifications
{
    public sealed class GetMyNotificationsQuery : BasePagedQuery<GetMyNotificationsQueryDto>
    {
        public string? Filter { get; init; } = "all";
    }
}