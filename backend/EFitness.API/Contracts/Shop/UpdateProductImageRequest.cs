using Microsoft.AspNetCore.Http;

namespace EFitness.API.Contracts.Shop
{
    public class UpdateProductImageRequest
    {
        public IFormFile File { get; set; } = null!;
    }
}
