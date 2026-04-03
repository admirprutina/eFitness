using EFitness.Application.Common.Storage;

namespace EFitness.Application.Modules.Shop.ProductImages.Commands.Create
{
    public static class FileUploadValidator
    {
        private static readonly string[] AllowedExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public static void Validate(FileUploadDto file)
        {
            if (file is null)
                throw new ValidationException("File is required.");

            if (file.Length <= 0)
                throw new ValidationException($"File '{file.FileName}' is empty.");

            if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                throw new ValidationException($"File '{file.FileName}' is not a valid image.");

            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            {
                var allowed = string.Join(", ", AllowedExtensions);
                throw new ValidationException($"File '{file.FileName}' has invalid type. Allowed: {allowed}.");
            }

            if (file.Length > MaxFileSizeBytes)
            {
                var maxMb = MaxFileSizeBytes / (1024 * 1024);
                throw new ValidationException(
                    $"File '{file.FileName}' is too large. Max allowed size is {maxMb} MB.");
            }
        }
    }
}
