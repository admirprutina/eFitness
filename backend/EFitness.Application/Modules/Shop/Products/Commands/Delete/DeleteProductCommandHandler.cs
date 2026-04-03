using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.Products.Commands.Delete
{
    public class DeleteProductCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteProductCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken ct)
        {
            
            

            
            var product = await ctx.ShopProducts
                .FirstOrDefaultAsync(x => x.ProductId == request.Id, ct);

            if (product is null)
                throw new NotFoundException("Product not found.");

            
            ctx.ShopProducts.Remove(product);
            await ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
