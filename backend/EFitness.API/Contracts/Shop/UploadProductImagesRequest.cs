using Microsoft.AspNetCore.Http;

namespace EFitness.API.Contracts.Shop
{
    
    public class UploadProductImagesRequest
    {
        public List<IFormFile> Files { get; set; } = new();
    }
}

