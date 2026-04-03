namespace EFitness.Application.Modules.Shop.Products.Commands.Update
{
    public sealed class UpdateProductCommandHandler(IAppDbContext ctx)
        : IRequestHandler<UpdateProductCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken ct)
        {
            var entity = await ctx.ShopProducts
                .FirstOrDefaultAsync(x => x.ProductId == request.Id, ct);

            if (entity is null)
                throw new NotFoundException($"Product (ID={request.Id}) not found.");

            var nameExists = await ctx.ShopProducts
                .AnyAsync(x =>
                    x.ProductId != request.Id &&
                    x.Name.ToLower() == request.Name.ToLower(),
                    ct);

            if (nameExists)
                throw new ConflictException("Product with the same name already exists.");

            var categoryExists = await ctx.ShopProductCategories
                .AnyAsync(x => x.CategoryId == request.CategoryId, ct);

            if (!categoryExists)
                throw new ValidationException("Invalid CategoryId.");

           

            entity.Name = request.Name.Trim();
            entity.Description = request.Description?.Trim();
            entity.Price = request.Price;
            entity.Quantity = request.Quantity;
            entity.CategoryId = request.CategoryId; 

            await ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
