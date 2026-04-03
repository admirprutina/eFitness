namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.CreateReply
{
    public sealed class CreateSupportReplyCommand : IRequest<int>
    {
        public int SupportRequestId { get; set; }
        public string Message { get; set; } = null!;
    }
}