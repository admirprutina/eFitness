namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetById
{
    public sealed class GetSupportRequestByIdQuery : IRequest<GetSupportRequestByIdQueryDto>
    {
        public int Id { get; set; }
    }
}