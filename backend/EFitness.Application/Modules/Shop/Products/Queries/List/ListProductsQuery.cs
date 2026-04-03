using EFitness.Application.Common;

namespace EFitness.Application.Modules.Shop.Products.Queries.List
{
    public sealed class ListProductsQuery : BasePagedQuery<ListProductsQueryDto>
    {
        public string? Search { get; init; }
        public int? CategoryId { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
        public bool? InStockOnly { get; init; }

        public string? SortBy { get; init; }  
        public string? SortDir { get; init; }  
    }
}
