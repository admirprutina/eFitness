using EFitness.Application.Common.Storage;

namespace EFitness.Application.Modules.Shop.ProductImages.Commands.Update
{
    public sealed class UpdateProductImageCommand : IRequest<string>
    {
        public int ProductId { get; set; }
        public int ImageId { get; set; }
        public FileUploadDto File { get; set; } = null!;
    }
}

