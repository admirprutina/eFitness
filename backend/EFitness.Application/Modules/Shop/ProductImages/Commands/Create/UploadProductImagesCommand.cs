using EFitness.Application.Common.Storage;

namespace EFitness.Application.Modules.Shop.ProductImages.Commands.Create
{
    public class UploadProductImagesCommand : IRequest<IReadOnlyList<string>>
    {
        public int ProductId { get; set; }
        public List<FileUploadDto> Files { get; set; } = new();
    }

    
}
