namespace EFitness.Application.Common.Interfaces
{
    public interface IPushNotificationService
    {
        Task SendToTokenAsync(string token, string title, string body, CancellationToken ct = default);

        Task BroadcastAsync(string title, string body, CancellationToken ct = default);
    }
}
