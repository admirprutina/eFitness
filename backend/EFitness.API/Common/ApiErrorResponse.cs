namespace EFitness.API.Common
{
    public sealed class ApiErrorResponse
    {
        public int StatusCode { get; init; }
        public string Error { get; init; } = default!;
        public string? Detail { get; init; }
        public IDictionary<string, string[]>? Errors { get; init; }
        public string? TraceId { get; init; }
    }
}
