using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Training.Plans.Commands.Delete
{
    public class DeleteTrainingPlanCommandHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService)
        : IRequestHandler<DeleteTrainingPlanCommand>
    {
        public async Task Handle(DeleteTrainingPlanCommand request, CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Trainer", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "TRAINING_PLAN_DELETE_FORBIDDEN",
                    "Only trainers can delete training plans.");

            var trainer = await ctx.Trainers
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, ct);

            if (trainer is null)
                throw new NotFoundException("Trainer profile was not found.");

            var plan = await ctx.TrainingPlans
                .FirstOrDefaultAsync(x => x.TrainingPlanId == request.Id, ct);

            if (plan is null)
                throw new NotFoundException("Training plan was not found.");

            if (plan.TrainerId != trainer.TrainerId)
                throw new BusinessRuleException(
                    "TRAINING_PLAN_DELETE_FORBIDDEN",
                    "You can delete only your own training plans.");

            ctx.TrainingPlans.Remove(plan);
            await ctx.SaveChangesAsync(ct);
        }
    }
}