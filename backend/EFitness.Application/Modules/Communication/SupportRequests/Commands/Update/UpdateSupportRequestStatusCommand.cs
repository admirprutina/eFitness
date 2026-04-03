using EFitness.Domain.Enums;

namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.Update
{
    public sealed class UpdateSupportRequestStatusCommand : IRequest<Unit>
    {
        public int SupportRequestId { get; set; }
        public SupportRequestStatus Status { get; set; }
    }
}