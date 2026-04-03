using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Products.Commands.Create
{
    public class CreateProductCommandHandler(IAppDbContext ctx)
        : IRequestHandler<CreateProductCommand, int>
    {
        public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
        {
            var normalized = request.Name?.Trim();

            if (string.IsNullOrWhiteSpace(normalized))
                throw new ValidationException("Name is required.");

            bool exists = await ctx.ShopProducts
                .AnyAsync(x => x.Name == normalized, ct);

            if (exists)
                throw new ConflictException("Product with the same name already exists.");

            var categoryExists = await ctx.ShopProductCategories
                .AnyAsync(x => x.CategoryId == request.CategoryId, ct);

            if (!categoryExists)
                throw new ValidationException("Invalid CategoryId.");

        

            var product = new ShopProductEntity
            {
                Name = normalized!,
                Description = request.Description?.Trim(),
                Price = request.Price,
                Quantity = request.Quantity,
                CategoryId = request.CategoryId,
                AdminId = 1 
            };

            ctx.ShopProducts.Add(product);
            await ctx.SaveChangesAsync(ct);

            return product.ProductId;
        }
    }
}
