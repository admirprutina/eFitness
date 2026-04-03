using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Shop.ProductImages.Commands.Create;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.ProductImages.Commands.Update
{
    public sealed class UpdateProductImageCommandHandler : IRequestHandler<UpdateProductImageCommand, string>
    {
        private readonly IAppDbContext _ctx;
        private readonly IProductImageStorage _storage;

        public UpdateProductImageCommandHandler(IAppDbContext ctx, IProductImageStorage storage)
        {
            _ctx = ctx;
            _storage = storage;
        }

        public async Task<string> Handle(UpdateProductImageCommand request, CancellationToken ct)
        {
            FileUploadValidator.Validate(request.File);

            var entity = await _ctx.ProductImages
                .FirstOrDefaultAsync(x =>
                    x.ProductId == request.ProductId &&
                    x.ProductImageId == request.ImageId, ct);

            if (entity is null)
                throw new NotFoundException("Product image not found.");

            await _storage.DeleteAsync(entity.RelativePath, entity.ProductId, ct);

            var saved = await _storage.SaveAsync(request.File, request.ProductId, ct);

            entity.FileName = saved.FileName;
            entity.RelativePath = saved.RelativePath;
            entity.ContentType = request.File.ContentType;
            entity.SizeBytes = request.File.Length;

            await _ctx.SaveChangesAsync(ct);

            return saved.RelativePath;
        }
    }
}
