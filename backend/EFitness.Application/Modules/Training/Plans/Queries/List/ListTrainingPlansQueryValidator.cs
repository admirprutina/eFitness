namespace EFitness.Application.Modules.Training.Plans.Queries.List
{
    public sealed class ListTrainingPlansQueryValidator : AbstractValidator<ListTrainingPlansQuery>
    {
        private static readonly string[] AllowedSortBy =
        {
            "name",
            "duration",
            "created",
            "member"
        };

        private static readonly string[] AllowedSortDir =
        {
            "asc",
            "desc"
        };

        public ListTrainingPlansQueryValidator()
        {
            RuleFor(x => x.Paging.Page)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page must be >= 1.");

            RuleFor(x => x.Paging.PageSize)
                .GreaterThan(0)
                .WithMessage("PageSize must be > 0.")
                .LessThanOrEqualTo(100)
                .WithMessage("PageSize must be <= 100.");

            RuleFor(x => x.MemberId)
                .GreaterThan(0)
                .When(x => x.MemberId.HasValue)
                .WithMessage("MemberId must be > 0.");

            RuleFor(x => x.SessionId)
                .GreaterThan(0)
                .When(x => x.SessionId.HasValue)
                .WithMessage("SessionId must be > 0.");

            RuleFor(x => x.MinDurationDays)
                .GreaterThanOrEqualTo(1)
                .When(x => x.MinDurationDays.HasValue)
                .WithMessage("MinDurationDays must be >= 1.");

            RuleFor(x => x.MaxDurationDays)
                .GreaterThanOrEqualTo(1)
                .When(x => x.MaxDurationDays.HasValue)
                .WithMessage("MaxDurationDays must be >= 1.");

            RuleFor(x => x)
                .Must(x =>
                    !x.MinDurationDays.HasValue ||
                    !x.MaxDurationDays.HasValue ||
                    x.MinDurationDays <= x.MaxDurationDays)
                .WithMessage("MinDurationDays must be <= MaxDurationDays.");

            RuleFor(x => x.SortBy)
                .Must(v =>
                    string.IsNullOrWhiteSpace(v) ||
                    AllowedSortBy.Contains(v.Trim().ToLower()))
                .WithMessage("SortBy must be one of: name, duration, created, member.");

            RuleFor(x => x.SortDir)
                .Must(v =>
                    string.IsNullOrWhiteSpace(v) ||
                    AllowedSortDir.Contains(v.Trim().ToLower()))
                .WithMessage("SortDir must be one of: asc, desc.");
        }
    }
}