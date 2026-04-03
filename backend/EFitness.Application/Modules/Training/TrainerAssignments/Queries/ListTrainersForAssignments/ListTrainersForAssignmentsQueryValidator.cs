namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.ListTrainers
{
    public sealed class ListTrainersForAssignmentsQueryValidator
        : AbstractValidator<ListTrainersForAssignmentsQuery>
    {
        private static readonly string[] AllowedSortBy =
        {
            "name",
            "email",
            "specialization",
            "members"
        };

        private static readonly string[] AllowedSortDir =
        {
            "asc",
            "desc"
        };

        public ListTrainersForAssignmentsQueryValidator()
        {
            RuleFor(x => x.Paging.Page)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page must be >= 1.");

            RuleFor(x => x.Paging.PageSize)
                .GreaterThan(0)
                .WithMessage("PageSize must be > 0.")
                .LessThanOrEqualTo(100)
                .WithMessage("PageSize must be <= 100.");

            RuleFor(x => x.SortBy)
                .Must(v =>
                    string.IsNullOrWhiteSpace(v) ||
                    AllowedSortBy.Contains(v.Trim().ToLower()))
                .WithMessage("SortBy must be one of: name, email, specialization, members.");

            RuleFor(x => x.SortDir)
                .Must(v =>
                    string.IsNullOrWhiteSpace(v) ||
                    AllowedSortDir.Contains(v.Trim().ToLower()))
                .WithMessage("SortDir must be one of: asc, desc.");
        }
    }
}