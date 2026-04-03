namespace EFitness.Application.Modules.Shop.ProductCategories.Queries.List
{
    public sealed class ListProductCategoriesQueryHandler(IAppDbContext ctx) : IRequestHandler<ListProductCategoriesQuery, IReadOnlyList<ListProductCategoriesQueryDto>>
    {
        public async Task<IReadOnlyList<ListProductCategoriesQueryDto>> Handle(ListProductCategoriesQuery request, CancellationToken ct)
        {
            var q = ctx.ShopProductCategories.AsNoTracking();

            if (request.OnlyActive)
                q = q.Where(x => x.IsActive);

            var items = await q
                .OrderBy(x => x.Name)
                .Select(x => new ListProductCategoriesQueryDto
                {
                    CategoryId = x.CategoryId,
                    Name = x.Name
                })
                .ToListAsync(ct);

            return items;
        }
    }
}
