using EFitness.Domain.Enums;

namespace EFitness.Application.Common.Interfaces
{
    public interface INotificationService
    {
        Task CreateAsync(
            int userId,
            string title,
            string message,
            NotificationCategory category,
            NotificationPriority priority,
            string? actionUrl = null,
            CancellationToken ct = default);
    }
}