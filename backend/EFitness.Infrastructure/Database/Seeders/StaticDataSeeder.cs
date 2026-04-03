using EFitness.Domain.Entities;

namespace EFitness.Infrastructure.Database.Seeders
{
    public static class StaticDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            SeedTrainingSessions(modelBuilder);
        }

        private static void SeedTrainingSessions(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TrainingSessionEntity>().HasData(
                new TrainingSessionEntity
                {
                    SessionId = 1,
                    Name = "Push",
                    Description = "Bench Press - 4x8; Incline Dumbbell Press - 3x10; Overhead Press - 4x8; Lateral Raises - 3x12; Triceps Pushdown - 3x12; Overhead Triceps Extension - 3x10",
                    DefaultDurationMinutes = 60
                },
                new TrainingSessionEntity
                {
                    SessionId = 2,
                    Name = "Pull",
                    Description = "Lat Pulldown - 4x10; Barbell Row - 4x8; Seated Cable Row - 3x10; Face Pull - 3x12; Barbell Curl - 3x10; Hammer Curl - 3x12",
                    DefaultDurationMinutes = 60
                },
                new TrainingSessionEntity
                {
                    SessionId = 3,
                    Name = "Legs",
                    Description = "Barbell Squat - 4x8; Romanian Deadlift - 4x10; Leg Press - 3x12; Walking Lunges - 3x12 each leg; Leg Curl - 3x12; Standing Calf Raise - 4x15",
                    DefaultDurationMinutes = 75
                },
                new TrainingSessionEntity
                {
                    SessionId = 4,
                    Name = "Upper Body",
                    Description = "Bench Press - 4x8; Pull-Ups or Lat Pulldown - 4x10; Seated Dumbbell Shoulder Press - 3x10; Barbell Row - 3x8; Lateral Raises - 3x12; Cable Curl - 3x12; Triceps Pushdown - 3x12",
                    DefaultDurationMinutes = 65
                },
                new TrainingSessionEntity
                {
                    SessionId = 5,
                    Name = "Lower Body",
                    Description = "Back Squat - 4x8; Romanian Deadlift - 4x10; Bulgarian Split Squat - 3x10 each leg; Leg Extension - 3x12; Leg Curl - 3x12; Seated Calf Raise - 4x15",
                    DefaultDurationMinutes = 70
                },
                new TrainingSessionEntity
                {
                    SessionId = 6,
                    Name = "Full Body",
                    Description = "Barbell Squat - 4x8; Bench Press - 4x8; Bent Over Row - 4x8; Romanian Deadlift - 3x10; Shoulder Press - 3x10; Plank - 3x45 sec",
                    DefaultDurationMinutes = 75
                },
                new TrainingSessionEntity
                {
                    SessionId = 7,
                    Name = "Chest",
                    Description = "Flat Bench Press - 4x8; Incline Dumbbell Press - 4x10; Cable Fly - 3x12; Machine Chest Press - 3x10; Push-Ups - 3x15",
                    DefaultDurationMinutes = 55
                },
                new TrainingSessionEntity
                {
                    SessionId = 8,
                    Name = "Back",
                    Description = "Deadlift - 4x6; Lat Pulldown - 4x10; Barbell Row - 4x8; Single Arm Dumbbell Row - 3x10 each side; Face Pull - 3x12; Hyperextensions - 3x15",
                    DefaultDurationMinutes = 60
                },
                new TrainingSessionEntity
                {
                    SessionId = 9,
                    Name = "Arms",
                    Description = "Barbell Curl - 4x10; Hammer Curl - 3x12; Preacher Curl - 3x10; Close-Grip Bench Press - 4x8; Triceps Pushdown - 3x12; Skull Crushers - 3x10",
                    DefaultDurationMinutes = 50
                },
                new TrainingSessionEntity
                {
                    SessionId = 10,
                    Name = "Shoulders",
                    Description = "Seated Dumbbell Shoulder Press - 4x8; Arnold Press - 3x10; Lateral Raises - 4x12; Front Raises - 3x12; Rear Delt Fly - 3x12; Shrugs - 4x15",
                    DefaultDurationMinutes = 50
                },
                new TrainingSessionEntity
                {
                    SessionId = 11,
                    Name = "Core",
                    Description = "Plank - 3x45 sec; Hanging Knee Raises - 3x15; Cable Crunch - 3x15; Russian Twists - 3x20; Leg Raises - 3x15; Mountain Climbers - 3x30 sec",
                    DefaultDurationMinutes = 35
                },
                new TrainingSessionEntity
                {
                    SessionId = 12,
                    Name = "Cardio",
                    Description = "Treadmill Walk - 10 min; Jogging - 15 min; Cycling - 15 min; Jump Rope - 5x1 min; Burpees - 3x12; Cool Down Walk - 5 min",
                    DefaultDurationMinutes = 40
                }
            );
        }
    }
}