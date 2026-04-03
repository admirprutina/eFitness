using EFitness.Application.Modules.Shop.ProductImages.Queries.List;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ListProductImagesQueryHandler : IRequestHandler<ListProductImagesQuery, IReadOnlyList<ProductImageListItemDto>>
{
    private readonly IAppDbContext _db;

    public ListProductImagesQueryHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProductImageListItemDto>> Handle(ListProductImagesQuery request, CancellationToken ct)
    {
        var items = await _db.ProductImages
            .AsNoTracking()
            .Where(x => x.ProductId == request.ProductId)
            .OrderByDescending(x => x.IsPrimary)
            .ThenByDescending(x => x.CreatedAtUtc)
            .Select(x => new ProductImageListItemDto
            {
                ProductImageId = x.ProductImageId,
                RelativePath = x.RelativePath,
                FileName = x.FileName,
                IsPrimary = x.IsPrimary,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);

        return items;
    }
}
