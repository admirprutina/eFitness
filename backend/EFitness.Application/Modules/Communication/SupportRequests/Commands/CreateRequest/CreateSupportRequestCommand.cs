namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.CreateRequest
{
    public sealed class CreateSupportRequestCommand : IRequest<int>
    {
        public string Subject { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}