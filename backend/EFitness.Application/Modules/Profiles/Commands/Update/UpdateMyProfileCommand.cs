namespace EFitness.Application.Modules.Profiles.Commands.Update
{
    public sealed class UpdateMyProfileCommand : IRequest<Unit>
    {
        // Member
        public double? Height { get; init; }
        public double? Weight { get; init; }
        public string? FitnessPreference { get; init; }
        public string? TrainingGoal { get; init; }

        // Trainer
        public string? Specialization { get; init; }
        public string? Experience { get; init; }
        public string? Certificates { get; init; }
        public string? Education { get; init; }

        // Admin
        public string? Position { get; init; }
        public string? Department { get; init; }
    }
}