namespace EFitness.Application.Common.Storage
{
    public class FileUploadDto
    {
        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public long Length { get; set; }
        public Stream Content { get; set; } = null!;
    }
}
