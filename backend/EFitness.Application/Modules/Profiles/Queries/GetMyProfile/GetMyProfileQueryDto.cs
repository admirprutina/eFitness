namespace EFitness.Application.Modules.Profile.Queries.GetMyProfile
{
    public sealed class GetMyProfileQueryDto
    {
        public int UserId { get; init; }
        public string FirstName { get; init; } = null!;
        public string LastName { get; init; } = null!;
        public string Email { get; init; } = null!;
        public DateTime RegisteredAt { get; init; }
        public bool IsActive { get; init; }
        public string Role { get; init; } = null!;

        // Member
        public int? MemberId { get; init; }
        public DateTime? JoinedAt { get; init; }
        public string? TrainingGoal { get; init; }
        public double? Height { get; init; }
        public double? Weight { get; init; }
        public string? FitnessPreference { get; init; }

        // Trainer
        public int? TrainerId { get; init; }
        public string? Specialization { get; init; }
        public string? Experience { get; init; }
        public string? Certificates { get; init; }
        public string? Education { get; init; }

        // Admin
        public int? AdminId { get; init; }
        public string? Position { get; init; }
        public string? Department { get; init; }
    }
}