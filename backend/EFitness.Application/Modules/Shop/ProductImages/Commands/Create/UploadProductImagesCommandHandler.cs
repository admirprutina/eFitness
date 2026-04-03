using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.ProductImages.Commands.Create
{
    public class UploadProductImagesCommandHandler : IRequestHandler<UploadProductImagesCommand, IReadOnlyList<string>>
    {
        private readonly IAppDbContext _ctx;
        private readonly IProductImageStorage _storage;

        public UploadProductImagesCommandHandler(IAppDbContext ctx, IProductImageStorage storage)
        {
            _ctx = ctx;
            _storage = storage;
        }

        public async Task<IReadOnlyList<string>> Handle(UploadProductImagesCommand request, CancellationToken ct)
        {
            if (request.Files is null || request.Files.Count == 0)
                throw new ValidationException("At least one image file is required.");

            var productExists = await _ctx.ShopProducts
                .AnyAsync(x => x.ProductId == request.ProductId, ct);

            if (!productExists)
                throw new NotFoundException("Product not found.");

            var hasPrimary = await _ctx.ProductImages
            .AnyAsync(x => x.ProductId == request.ProductId && x.IsPrimary, ct);

            foreach (var file in request.Files)
            {
                FileUploadValidator.Validate(file);
            }

            var resultPaths = new List<string>();

            bool isFirst = true;

            foreach (var file in request.Files)
            {
                var saved = await _storage.SaveAsync(file, request.ProductId, ct);

                var entity = new ProductImageEntity
                {
                    ProductId = request.ProductId,
                    FileName = saved.FileName,
                    RelativePath = saved.RelativePath,
                    ContentType = file.ContentType,
                    SizeBytes = file.Length,
                    IsPrimary = isFirst
                };

                isFirst = false;

                _ctx.ProductImages.Add(entity);
                resultPaths.Add(saved.RelativePath);
            }

            await _ctx.SaveChangesAsync(ct);

            return resultPaths;
        }
    }
}
