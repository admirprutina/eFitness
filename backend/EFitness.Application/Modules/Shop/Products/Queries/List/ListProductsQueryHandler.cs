using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Products.Queries.List
{
    public sealed class ListProductsQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListProductsQuery, PageResult<ListProductsQueryDto>>
    {
        public async Task<PageResult<ListProductsQueryDto>> Handle(ListProductsQuery request, CancellationToken ct)
        {
            IQueryable<ShopProductEntity> q = ctx.ShopProducts
                .AsNoTracking()
                .Include(x => x.Category)
                .Include(x => x.Images);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var searchTerm = request.Search.Trim();
                q = q.Where(x => x.Name.Contains(searchTerm));
            }

            if (request.CategoryId.HasValue)
            {
                int categoryId = request.CategoryId.Value;
                q = q.Where(x => x.CategoryId == categoryId);
            }

            if (request.MinPrice.HasValue)
            {
                decimal min = request.MinPrice.Value;
                q = q.Where(x => x.Price >= min);
            }

            if (request.MaxPrice.HasValue)
            {
                decimal max = request.MaxPrice.Value;
                q = q.Where(x => x.Price <= max);
            }

            if (request.InStockOnly.HasValue && request.InStockOnly.Value)
            {
                q = q.Where(x => x.Quantity > 0);
            }

            var sortBy = (request.SortBy ?? "name").Trim().ToLowerInvariant();
            var sortDir = (request.SortDir ?? "asc").Trim().ToLowerInvariant();
            bool desc = sortDir == "desc";

            q = sortBy switch
            {
                "price" => desc ? q.OrderByDescending(x => x.Price) : q.OrderBy(x => x.Price),
                "quantity" => desc ? q.OrderByDescending(x => x.Quantity) : q.OrderBy(x => x.Quantity),
                "category" => desc
                    ? q.OrderByDescending(x => x.Category != null ? x.Category.Name : "")
                    : q.OrderBy(x => x.Category != null ? x.Category.Name : ""),
                _ => desc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
            };

            var projectedQuery = q.Select(x => new ListProductsQueryDto
            {
                ProductId = x.ProductId,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Quantity = x.Quantity,

                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.Name : null,

                PrimaryImageRelativePath = x.Images
                .Where(i => i.IsPrimary)
                .Select(i => i.RelativePath)
                .FirstOrDefault()
                ?? x.Images.Select(i => i.RelativePath).FirstOrDefault()


            });

            return await PageResult<ListProductsQueryDto>
                .FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}
