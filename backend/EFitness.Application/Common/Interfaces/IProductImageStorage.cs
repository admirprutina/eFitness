using EFitness.Application.Common.Storage;

namespace EFitness.Application.Common.Interfaces
{

    public interface IProductImageStorage
    {
        Task<ProductImageStorageResult> SaveAsync(FileUploadDto file, int productId, CancellationToken ct);
        Task DeleteAsync(string relativePath, int productId, CancellationToken ct);
    }
}
