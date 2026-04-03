using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Products.Queries.GetById
{
    public class GetProductByIdQueryHandler(IAppDbContext ctx)
        : IRequestHandler<GetProductByIdQuery, GetProductByIdQueryDto>
    {
        public async Task<GetProductByIdQueryDto> Handle(GetProductByIdQuery request, CancellationToken ct)
        {
            var query = ctx.ShopProducts
                .AsNoTracking()
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Where(p => p.ProductId == request.Id);

            var dto = await query
                .Select(p => new GetProductByIdQueryDto
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Quantity = p.Quantity,

                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,

                    Images = p.Images
                        .Select(img => new ProductImageDto
                        {
                            Id = img.ProductImageId,
                            RelativePath = img.RelativePath,
                            IsPrimary = img.IsPrimary
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(ct);

            if (dto is null)
                throw new NotFoundException($"Product with ID={request.Id} not found.");

            return dto;
        }
    }
}
