using EFitness.Application.Common.Interfaces;
using EFitness.Application.Common.Storage;
using Microsoft.AspNetCore.Hosting;

namespace EFitness.Infrastructure.Services.Storage
{
    public class ProductImageStorage : IProductImageStorage
    {
        private readonly IWebHostEnvironment _env;

        public ProductImageStorage(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<ProductImageStorageResult> SaveAsync(FileUploadDto file, int productId, CancellationToken ct)
        {
            var root = Path.Combine(_env.ContentRootPath, "uploads", "products", productId.ToString());
            Directory.CreateDirectory(root);

            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var physicalPath = Path.Combine(root, fileName);

            file.Content.Position = 0;

            await using (var stream = new FileStream(physicalPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await file.Content.CopyToAsync(stream, ct);
            }

            var relativePath = $"/uploads/products/{productId}/{fileName}";
            return new ProductImageStorageResult(fileName, relativePath);
        }

        public Task DeleteAsync(string relativePath, int productId, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            var trimmed = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.ContentRootPath, trimmed);

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }
    }
}
