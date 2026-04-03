using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.ProductImages.Commands.SetPrimary
{
    public sealed class SetPrimaryProductImageCommandHandler : IRequestHandler<SetPrimaryProductImageCommand>
    {
        private readonly IAppDbContext _ctx;

        public SetPrimaryProductImageCommandHandler(IAppDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task Handle(SetPrimaryProductImageCommand request, CancellationToken ct)
        {
            var target = await _ctx.ProductImages
                .FirstOrDefaultAsync(x =>
                    x.ProductId == request.ProductId &&
                    x.ProductImageId == request.ImageId, ct);

            if (target is null)
                throw new NotFoundException("Product image not found.");

            var all = await _ctx.ProductImages
                .Where(x => x.ProductId == request.ProductId)
                .ToListAsync(ct);

            foreach (var img in all)
                img.IsPrimary = false;

            target.IsPrimary = true;

            await _ctx.SaveChangesAsync(ct);
        }
    }
}
