using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.ProductImages.Commands.Delete
{
    public sealed class DeleteProductImageCommandHandler : IRequestHandler<DeleteProductImageCommand>
    {
        private readonly IAppDbContext _ctx;
        private readonly IProductImageStorage _storage;

        public DeleteProductImageCommandHandler(IAppDbContext ctx, IProductImageStorage storage)
        {
            _ctx = ctx;
            _storage = storage;
        }

        public async Task Handle(DeleteProductImageCommand request, CancellationToken ct)
        {
            var entity = await _ctx.ProductImages
                .FirstOrDefaultAsync(x =>
                    x.ProductId == request.ProductId &&
                    x.ProductImageId == request.ImageId, ct);

            if (entity is null)
                throw new NotFoundException("Product image not found.");

            bool wasPrimary = entity.IsPrimary;

            await _storage.DeleteAsync(entity.RelativePath, request.ProductId, ct);

            _ctx.ProductImages.Remove(entity);

            if (wasPrimary)
            {
                var nextPrimary = await _ctx.ProductImages
                    .Where(x => x.ProductId == request.ProductId)
                    .OrderByDescending(x => x.CreatedAtUtc)
                    .FirstOrDefaultAsync(ct);

                if (nextPrimary != null)
                {
                    nextPrimary.IsPrimary = true;
                }
            }

            await _ctx.SaveChangesAsync(ct);
        }
    }
}
