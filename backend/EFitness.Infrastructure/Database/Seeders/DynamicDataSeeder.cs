using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Infrastructure.Database.Seeders
{
    public static class DynamicDataSeeder
    {
        public static async Task SeedAsync(DatabaseContext ctx, IPasswordHasher<UserEntity> hasher)
        {
            var adminRole = await EnsureRoleAsync(ctx, "Admin");
            var memberRole = await EnsureRoleAsync(ctx, "Member");
            var trainerRole = await EnsureRoleAsync(ctx, "Trainer");

            await SeedDefaultAdminAsync(ctx, hasher, adminRole.RoleId);
            await SeedDefaultMemberAsync(ctx, hasher, memberRole.RoleId);
            await SeedDefaultTrainerAsync(ctx, hasher, trainerRole.RoleId);

            await SeedAdditionalTrainersAsync(ctx, hasher, trainerRole.RoleId);
            await SeedAdditionalMembersAsync(ctx, hasher, memberRole.RoleId);

            await SeedTrainerAssignmentsAsync(ctx);
            await SeedTrainingPlansAsync(ctx);
        }

        private static async Task<RoleEntity> EnsureRoleAsync(DatabaseContext ctx, string roleName)
        {
            var role = await ctx.Roles.FirstOrDefaultAsync(r => r.Name == roleName);

            if (role is null)
            {
                role = new RoleEntity
                {
                    Name = roleName
                };

                ctx.Roles.Add(role);
                await ctx.SaveChangesAsync();
            }

            return role;
        }

        private static async Task SeedDefaultAdminAsync(
            DatabaseContext ctx,
            IPasswordHasher<UserEntity> hasher,
            int adminRoleId)
        {
            var email = "test@efitness.com";
            var user = await ctx.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
            {
                user = new UserEntity
                {
                    FirstName = "Test",
                    LastName = "Admin",
                    Email = email,
                    RegisteredAt = DateTime.UtcNow,
                    IsActive = true,
                    RoleId = adminRoleId,
                    TokenVersion = 0,
                    FailedLoginAttempts = 0
                };

                user.PasswordHash = hasher.HashPassword(user, "Test123!");
                ctx.Users.Add(user);
                await ctx.SaveChangesAsync();
            }

            // Ako kasnije budeš htio i AdminEntity seedati,
            // ovdje se može dodati logika kada mi pošalješ AdminEntity.
        }

        private static async Task SeedDefaultMemberAsync(
            DatabaseContext ctx,
            IPasswordHasher<UserEntity> hasher,
            int memberRoleId)
        {
            var email = "test.member@efitness.com";
            var user = await ctx.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
            {
                user = new UserEntity
                {
                    FirstName = "Test",
                    LastName = "Member",
                    Email = email,
                    RegisteredAt = DateTime.UtcNow,
                    IsActive = true,
                    RoleId = memberRoleId,
                    TokenVersion = 0,
                    FailedLoginAttempts = 0
                };

                user.PasswordHash = hasher.HashPassword(user, "Test123!");
                ctx.Users.Add(user);
                await ctx.SaveChangesAsync();
            }

            var existingMember = await ctx.Members.FirstOrDefaultAsync(m => m.UserId == user.UserId);
            if (existingMember is null)
            {
                ctx.Members.Add(new MemberEntity
                {
                    UserId = user.UserId,
                    JoinedAt = DateTime.UtcNow.AddMonths(-2),
                    TrainingGoal = "Lose weight",
                    Height = 178,
                    Weight = 84,
                    FitnessPreference = "Gym workouts"
                });

                await ctx.SaveChangesAsync();
            }
        }

        private static async Task SeedDefaultTrainerAsync(
            DatabaseContext ctx,
            IPasswordHasher<UserEntity> hasher,
            int trainerRoleId)
        {
            var email = "test.trainer@efitness.com";
            var user = await ctx.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
            {
                user = new UserEntity
                {
                    FirstName = "Test",
                    LastName = "Trainer",
                    Email = email,
                    RegisteredAt = DateTime.UtcNow,
                    IsActive = true,
                    RoleId = trainerRoleId,
                    TokenVersion = 0,
                    FailedLoginAttempts = 0
                };

                user.PasswordHash = hasher.HashPassword(user, "Test123!");
                ctx.Users.Add(user);
                await ctx.SaveChangesAsync();
            }

            var existingTrainer = await ctx.Trainers.FirstOrDefaultAsync(t => t.UserId == user.UserId);
            if (existingTrainer is null)
            {
                ctx.Trainers.Add(new TrainerEntity
                {
                    UserId = user.UserId,
                    Specialization = "General Fitness",
                    Experience = "3 years",
                    Certificates = "Basic Training Certification",
                    Education = "Bachelor of Sports Science"
                });

                await ctx.SaveChangesAsync();
            }
        }

        private static async Task SeedAdditionalTrainersAsync(
            DatabaseContext ctx,
            IPasswordHasher<UserEntity> hasher,
            int trainerRoleId)
        {
            var trainers = new List<(string FirstName, string LastName, string Email, string Specialization, string Experience, string Certificates, string? Education)>
            {
                ("Amina", "Kovac", "amina.trainer@efitness.com", "Weight Loss Coaching", "4 years", "NASM CPT", "Bachelor of Kinesiology"),
                ("Hamza", "Delic", "hamza.trainer@efitness.com", "Strength Training", "6 years", "Strength and Conditioning Certification", "Bachelor of Sports Science"),
                ("Lejla", "Hadzic", "lejla.trainer@efitness.com", "Functional Training", "5 years", "Functional Movement Certification", "Master of Physical Education"),
                ("Dino", "Masic", "dino.trainer@efitness.com", "Bodybuilding", "7 years", "Bodybuilding Specialist Certification", "Bachelor of Fitness Coaching"),
                ("Sara", "Basic", "sara.trainer@efitness.com", "Nutrition Guidance", "3 years", "Nutrition for Fitness Certification", "Bachelor of Nutrition"),
                ("Faris", "Imamovic", "faris.trainer@efitness.com", "Rehabilitation Basics", "8 years", "Corrective Exercise Specialist", "Master of Rehabilitation Science")
            };

            foreach (var trainer in trainers)
            {
                await SeedTrainerAsync(
                    ctx,
                    hasher,
                    trainerRoleId,
                    trainer.FirstName,
                    trainer.LastName,
                    trainer.Email,
                    trainer.Specialization,
                    trainer.Experience,
                    trainer.Certificates,
                    trainer.Education);
            }
        }

        private static async Task SeedAdditionalMembersAsync(
            DatabaseContext ctx,
            IPasswordHasher<UserEntity> hasher,
            int memberRoleId)
        {
            var members = new List<(string FirstName, string LastName, string Email, string TrainingGoal, double? Height, double? Weight, string? FitnessPreference, DateTime JoinedAt)>
            {
                ("Adnan", "Memic", "adnan.member@efitness.com", "Muscle Gain", 182, 86, "Strength training", DateTime.UtcNow.AddMonths(-8)),
                ("Nejra", "Softic", "nejra.member@efitness.com", "Weight Loss", 168, 72, "Cardio and gym", DateTime.UtcNow.AddMonths(-6)),
                ("Faris", "Kadic", "faris.member@efitness.com", "General Fitness", 180, 79, "Mixed workouts", DateTime.UtcNow.AddMonths(-4)),
                ("Amina", "Besic", "amina.member@efitness.com", "Endurance", 165, 58, "Cardio training", DateTime.UtcNow.AddMonths(-5)),
                ("Haris", "Niksic", "haris.member@efitness.com", "Strength", 187, 93, "Powerlifting", DateTime.UtcNow.AddMonths(-10)),
                ("Lejla", "Toric", "lejla.member@efitness.com", "Weight Loss", 170, 67, "Gym workouts", DateTime.UtcNow.AddMonths(-3)),
                ("Kenan", "Zukic", "kenan.member@efitness.com", "Muscle Gain", 185, 88, "Bodybuilding", DateTime.UtcNow.AddMonths(-7)),
                ("Sara", "Husic", "sara.member@efitness.com", "General Fitness", 167, 61, "Group workouts", DateTime.UtcNow.AddMonths(-2)),
                ("Amar", "Selimovic", "amar.member@efitness.com", "Strength", 183, 90, "Heavy lifting", DateTime.UtcNow.AddMonths(-9)),
                ("Emina", "Sehic", "emina.member@efitness.com", "Endurance", 169, 59, "Running and conditioning", DateTime.UtcNow.AddMonths(-1)),
                ("Tarik", "Mujic", "tarik.member@efitness.com", "Weight Loss", 176, 95, "Fat loss training", DateTime.UtcNow.AddMonths(-11)),
                ("Lamija", "Beganovic", "lamija.member@efitness.com", "General Fitness", 164, 56, "Pilates and gym", DateTime.UtcNow.AddMonths(-4)),
                ("Nedim", "Kurtic", "nedim.member@efitness.com", "Muscle Gain", 181, 77, "Hypertrophy training", DateTime.UtcNow.AddMonths(-6)),
                ("Ajla", "Smajic", "ajla.member@efitness.com", "Weight Loss", 166, 64, "Cardio fitness", DateTime.UtcNow.AddMonths(-2))
            };

            foreach (var member in members)
            {
                await SeedMemberAsync(
                    ctx,
                    hasher,
                    memberRoleId,
                    member.FirstName,
                    member.LastName,
                    member.Email,
                    member.TrainingGoal,
                    member.Height,
                    member.Weight,
                    member.FitnessPreference,
                    member.JoinedAt);
            }
        }

        private static async Task SeedTrainerAsync(
            DatabaseContext ctx,
            IPasswordHasher<UserEntity> hasher,
            int trainerRoleId,
            string firstName,
            string lastName,
            string email,
            string specialization,
            string experience,
            string certificates,
            string? education)
        {
            var user = await ctx.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
            {
                user = new UserEntity
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    RegisteredAt = DateTime.UtcNow,
                    IsActive = true,
                    RoleId = trainerRoleId,
                    TokenVersion = 0,
                    FailedLoginAttempts = 0
                };

                user.PasswordHash = hasher.HashPassword(user, "Test123!");
                ctx.Users.Add(user);
                await ctx.SaveChangesAsync();
            }

            var existingTrainer = await ctx.Trainers.FirstOrDefaultAsync(t => t.UserId == user.UserId);
            if (existingTrainer is null)
            {
                ctx.Trainers.Add(new TrainerEntity
                {
                    UserId = user.UserId,
                    Specialization = specialization,
                    Experience = experience,
                    Certificates = certificates,
                    Education = education
                });

                await ctx.SaveChangesAsync();
            }
        }

        private static async Task SeedMemberAsync(
            DatabaseContext ctx,
            IPasswordHasher<UserEntity> hasher,
            int memberRoleId,
            string firstName,
            string lastName,
            string email,
            string trainingGoal,
            double? height,
            double? weight,
            string? fitnessPreference,
            DateTime joinedAt)
        {
            var user = await ctx.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
            {
                user = new UserEntity
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    RegisteredAt = DateTime.UtcNow,
                    IsActive = true,
                    RoleId = memberRoleId,
                    TokenVersion = 0,
                    FailedLoginAttempts = 0
                };

                user.PasswordHash = hasher.HashPassword(user, "Test123!");
                ctx.Users.Add(user);
                await ctx.SaveChangesAsync();
            }

            var existingMember = await ctx.Members.FirstOrDefaultAsync(m => m.UserId == user.UserId);
            if (existingMember is null)
            {
                ctx.Members.Add(new MemberEntity
                {
                    UserId = user.UserId,
                    JoinedAt = joinedAt,
                    TrainingGoal = trainingGoal,
                    Height = height,
                    Weight = weight,
                    FitnessPreference = fitnessPreference
                });

                await ctx.SaveChangesAsync();
            }
        }

        private static async Task SeedTrainerAssignmentsAsync(DatabaseContext ctx)
        {
            var trainers = await ctx.Trainers
                .Include(t => t.User)
                .OrderBy(t => t.TrainerId)
                .ToListAsync();

            var members = await ctx.Members
                .Include(m => m.User)
                .OrderBy(m => m.MemberId)
                .ToListAsync();

            if (!trainers.Any() || !members.Any())
                return;

            for (int i = 0; i < members.Count; i++)
            {
                var member = members[i];
                var trainer = trainers[i % trainers.Count];

                var existingActiveAssignment = await ctx.TrainerAssignments
                    .FirstOrDefaultAsync(x => x.MemberId == member.MemberId && x.Status == "Active");

                if (existingActiveAssignment is null)
                {
                    ctx.TrainerAssignments.Add(new TrainerAssignmentEntity
                    {
                        MemberId = member.MemberId,
                        TrainerId = trainer.TrainerId,
                        AssignedAt = DateTime.UtcNow.AddDays(-(i + 1) * 3),
                        Status = "Active"
                    });
                }
            }

            await ctx.SaveChangesAsync();
        }

        private static async Task SeedTrainingPlansAsync(DatabaseContext ctx)
        {
            var assignments = await ctx.TrainerAssignments
                .Where(x => x.Status == "Active")
                .OrderBy(x => x.AssignmentId)
                .ToListAsync();

            if (!assignments.Any())
                return;

            var sessions = await ctx.TrainingSessions
                .OrderBy(x => x.SessionId)
                .ToListAsync();

            if (!sessions.Any())
                return;

            foreach (var assignment in assignments)
            {
                var existingPlan = await ctx.TrainingPlans
                    .FirstOrDefaultAsync(x => x.MemberId == assignment.MemberId);

                if (existingPlan is not null)
                    continue;

                var member = await ctx.Members
                    .Include(x => x.User)
                    .FirstOrDefaultAsync(x => x.MemberId == assignment.MemberId);

                if (member is null)
                    continue;

                var plan = new TrainingPlanEntity
                {
                    MemberId = assignment.MemberId,
                    TrainerId = assignment.TrainerId,
                    Name = BuildPlanName(member.TrainingGoal),
                    Description = BuildPlanDescription(member.TrainingGoal),
                    DurationDays = BuildPlanDuration(member.TrainingGoal),
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-7)
                };

                ctx.TrainingPlans.Add(plan);
                await ctx.SaveChangesAsync();

                await SeedTrainingPlanSessionsAsync(ctx, plan.TrainingPlanId, sessions, member.TrainingGoal);
            }
        }

        private static async Task SeedTrainingPlanSessionsAsync(
            DatabaseContext ctx,
            int trainingPlanId,
            List<TrainingSessionEntity> sessions,
            string trainingGoal)
        {
            var existingSessions = await ctx.TrainingPlanSessions
                .Where(x => x.TrainingPlanId == trainingPlanId)
                .AnyAsync();

            if (existingSessions)
                return;

            var selectedSessions = SelectSessionsForGoal(sessions, trainingGoal);

            var dayOrder = 1;
            foreach (var session in selectedSessions)
            {
                ctx.TrainingPlanSessions.Add(new TrainingPlanSessionEntity
                {
                    TrainingPlanId = trainingPlanId,
                    SessionId = session.SessionId,
                    DayOrder = dayOrder,
                    Notes = $"Day {dayOrder} session for {trainingGoal.ToLower()} goal."
                });

                dayOrder++;
            }

            await ctx.SaveChangesAsync();
        }

        private static List<TrainingSessionEntity> SelectSessionsForGoal(
            List<TrainingSessionEntity> sessions,
            string trainingGoal)
        {
            var normalizedGoal = trainingGoal.Trim().ToLower();

            var preferred = new List<TrainingSessionEntity>();

            if (normalizedGoal.Contains("weight loss"))
            {
                preferred = sessions
                    .Where(x =>
                        x.Name.ToLower().Contains("cardio") ||
                        x.Name.ToLower().Contains("fat") ||
                        x.Name.ToLower().Contains("full body"))
                    .Take(4)
                    .ToList();
            }
            else if (normalizedGoal.Contains("muscle"))
            {
                preferred = sessions
                    .Where(x =>
                        x.Name.ToLower().Contains("strength") ||
                        x.Name.ToLower().Contains("upper") ||
                        x.Name.ToLower().Contains("lower") ||
                        x.Name.ToLower().Contains("hypertrophy") ||
                        x.Name.ToLower().Contains("body"))
                    .Take(4)
                    .ToList();
            }
            else if (normalizedGoal.Contains("strength"))
            {
                preferred = sessions
                    .Where(x =>
                        x.Name.ToLower().Contains("strength") ||
                        x.Name.ToLower().Contains("power") ||
                        x.Name.ToLower().Contains("upper") ||
                        x.Name.ToLower().Contains("lower"))
                    .Take(4)
                    .ToList();
            }
            else if (normalizedGoal.Contains("endurance"))
            {
                preferred = sessions
                    .Where(x =>
                        x.Name.ToLower().Contains("cardio") ||
                        x.Name.ToLower().Contains("endurance") ||
                        x.Name.ToLower().Contains("conditioning"))
                    .Take(4)
                    .ToList();
            }
            else
            {
                preferred = sessions.Take(4).ToList();
            }

            if (preferred.Count < 3)
            {
                preferred = sessions.Take(4).ToList();
            }

            return preferred;
        }

        private static string BuildPlanName(string trainingGoal)
        {
            var normalizedGoal = trainingGoal.Trim().ToLower();

            if (normalizedGoal.Contains("weight loss"))
                return "Weight Loss Starter Plan";

            if (normalizedGoal.Contains("muscle"))
                return "Muscle Gain Foundation Plan";

            if (normalizedGoal.Contains("strength"))
                return "Strength Progression Plan";

            if (normalizedGoal.Contains("endurance"))
                return "Endurance Improvement Plan";

            return "General Fitness Plan";
        }

        private static string BuildPlanDescription(string trainingGoal)
        {
            var normalizedGoal = trainingGoal.Trim().ToLower();

            if (normalizedGoal.Contains("weight loss"))
                return "A structured plan focused on calorie-burning sessions, consistency, and progressive conditioning.";

            if (normalizedGoal.Contains("muscle"))
                return "A progressive training plan designed to support hypertrophy, recovery, and steady muscle development.";

            if (normalizedGoal.Contains("strength"))
                return "A focused strength-based plan built around progressive overload and compound training sessions.";

            if (normalizedGoal.Contains("endurance"))
                return "A cardio-oriented plan created to improve stamina, work capacity, and overall endurance.";

            return "A balanced training plan designed to improve general fitness, mobility, and consistency.";
        }

        private static int BuildPlanDuration(string trainingGoal)
        {
            var normalizedGoal = trainingGoal.Trim().ToLower();

            if (normalizedGoal.Contains("weight loss"))
                return 30;

            if (normalizedGoal.Contains("muscle"))
                return 45;

            if (normalizedGoal.Contains("strength"))
                return 60;

            if (normalizedGoal.Contains("endurance"))
                return 45;

            return 30;
        }
    }
}