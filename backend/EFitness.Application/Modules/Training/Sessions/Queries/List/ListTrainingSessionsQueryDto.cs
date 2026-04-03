namespace EFitness.Application.Modules.Training.Sessions.Queries.List
{
    public sealed class ListTrainingSessionsQueryDto
    {
        public int SessionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DefaultDurationMinutes { get; set; }
    }
}