namespace EFitness.Application.Modules.Training.Plans.Queries.GetById
{
    public class GetTrainingPlanByIdQuery : IRequest<GetTrainingPlanByIdQueryDto>
    {
        public int Id { get; set; }
    }
}