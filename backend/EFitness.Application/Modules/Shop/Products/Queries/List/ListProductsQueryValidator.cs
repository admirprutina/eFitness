using FluentValidation;

namespace EFitness.Application.Modules.Shop.Products.Queries.List
{
    public sealed class ListProductsQueryValidator : AbstractValidator<ListProductsQuery>
    {
        private static readonly string[] AllowedSortBy = { "name", "price", "quantity", "category" };
        private static readonly string[] AllowedSortDir = { "asc", "desc" };

        public ListProductsQueryValidator()
        {
            RuleFor(x => x.Paging.Page)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page must be >= 1.");

            RuleFor(x => x.Paging.PageSize)
                .GreaterThan(0)
                .WithMessage("PageSize must be > 0.")
                .LessThanOrEqualTo(100)
                .WithMessage("PageSize must be <= 100.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0)
                .When(x => x.CategoryId.HasValue)
                .WithMessage("CategoryId must be > 0.");

            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinPrice.HasValue)
                .WithMessage("MinPrice must be >= 0.");

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxPrice.HasValue)
                .WithMessage("MaxPrice must be >= 0.");

            RuleFor(x => x)
                .Must(x => !x.MinPrice.HasValue || !x.MaxPrice.HasValue || x.MinPrice.Value <= x.MaxPrice.Value)
                .WithMessage("MinPrice must be <= MaxPrice.");

            RuleFor(x => x.SortBy)
                .Must(v => string.IsNullOrWhiteSpace(v) || AllowedSortBy.Contains(v.Trim().ToLowerInvariant()))
                .WithMessage("SortBy must be one of: name, price, quantity, category.");

            RuleFor(x => x.SortDir)
                .Must(v => string.IsNullOrWhiteSpace(v) || AllowedSortDir.Contains(v.Trim().ToLowerInvariant()))
                .WithMessage("SortDir must be one of: asc, desc.");
        }
    }
}
