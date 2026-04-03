using System.Threading;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Services
{
    public interface ISubscriptionReminderService
    {
        Task ProcessAsync(CancellationToken ct);
    }
}
