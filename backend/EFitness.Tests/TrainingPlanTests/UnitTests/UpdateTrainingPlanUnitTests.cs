using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Training.Plans.Commands.Update;
using EFitness.Domain.Entities;

namespace EFitness.Tests.TrainingPlanTests.UnitTests;

public class UpdateTrainingPlanUnitTests
{
    private DatabaseContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var fakeClock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider();

        return new DatabaseContext(options, fakeClock);
    }

    [Fact]
    public async Task Handle_ShouldUpdateTrainingPlan_WhenRequestIsValid()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var trainerRole = new RoleEntity { RoleId = 1, Name = "Trainer" };
        var memberRole = new RoleEntity { RoleId = 2, Name = "Member" };

        context.Roles.AddRange(trainerRole, memberRole);

        var trainerUser = new UserEntity
        {
            UserId = 10,
            FirstName = "Trainer",
            LastName = "Test",
            Email = "trainer@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 1,
            Role = trainerRole
        };

        var memberUser = new UserEntity
        {
            UserId = 20,
            FirstName = "John",
            LastName = "Doe",
            Email = "member@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 2,
            Role = memberRole
        };

        context.Users.AddRange(trainerUser, memberUser);

        var trainer = new TrainerEntity
        {
            TrainerId = 1,
            UserId = 10,
            User = trainerUser,
            Specialization = "Strength",
            Experience = "5 years",
            Certificates = "NASM"
        };

        var member = new MemberEntity
        {
            MemberId = 1,
            UserId = 20,
            User = memberUser,
            JoinedAt = DateTime.UtcNow,
            TrainingGoal = "Lose weight"
        };

        context.Trainers.Add(trainer);
        context.Members.Add(member);

        context.TrainerAssignments.Add(new TrainerAssignmentEntity
        {
            TrainerId = 1,
            MemberId = 1,
            Status = "Active"
        });

        context.TrainingSessions.AddRange(
            new TrainingSessionEntity
            {
                SessionId = 101,
                Name = "Upper Body",
                Description = "Upper body training",
                DefaultDurationMinutes = 45
            },
            new TrainingSessionEntity
            {
                SessionId = 102,
                Name = "Leg Day",
                Description = "Leg training",
                DefaultDurationMinutes = 50
            });

        context.TrainingPlans.Add(new TrainingPlanEntity
        {
            TrainingPlanId = 100,
            MemberId = 1,
            Member = member,
            TrainerId = 1,
            Trainer = trainer,
            Name = "Old Plan",
            Description = "Old Desc",
            DurationDays = 20,
            CreatedAtUtc = DateTime.UtcNow,
            TrainingPlanSessions = new List<TrainingPlanSessionEntity>
            {
                new TrainingPlanSessionEntity
                {
                    TrainingPlanId = 100,
                    SessionId = 101,
                    DayOrder = 1,
                    Notes = "Old note"
                }
            }
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);
        currentUserMock.Setup(x => x.GetRole()).Returns("Trainer");

        var notificationServiceMock = new Mock<INotificationService>();
        notificationServiceMock
            .Setup(x => x.CreateAsync(
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<EFitness.Domain.Enums.NotificationCategory>(),
                It.IsAny<EFitness.Domain.Enums.NotificationPriority>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new UpdateTrainingPlanCommandHandler(
            context,
            currentUserMock.Object,
            notificationServiceMock.Object);

        var command = new UpdateTrainingPlanCommand
        {
            Id = 100,
            MemberId = 1,
            Name = "  Updated Plan  ",
            Description = "  Updated description  ",
            DurationDays = 40,
            Sessions =
            [
                new UpdateTrainingPlanSessionItemDto
                {
                    SessionId = 102,
                    DayOrder = 2,
                    Notes = "  Updated notes  "
                }
            ]
        };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        var updatedPlan = await context.TrainingPlans
            .Include(x => x.TrainingPlanSessions)
            .FirstOrDefaultAsync(x => x.TrainingPlanId == 100);

        updatedPlan.Should().NotBeNull();
        updatedPlan!.Name.Should().Be("Updated Plan");
        updatedPlan.Description.Should().Be("Updated description");
        updatedPlan.DurationDays.Should().Be(40);

        updatedPlan.TrainingPlanSessions.Should().HaveCount(1);
        updatedPlan.TrainingPlanSessions.First().SessionId.Should().Be(102);
        updatedPlan.TrainingPlanSessions.First().DayOrder.Should().Be(2);
        updatedPlan.TrainingPlanSessions.First().Notes.Should().Be("Updated notes");

        notificationServiceMock.Verify(x => x.CreateAsync(
            20,
            "Workout Plan Updated",
            It.Is<string>(m => m.Contains("Updated Plan")),
            EFitness.Domain.Enums.NotificationCategory.Workout,
            EFitness.Domain.Enums.NotificationPriority.Normal,
            "/member/workouts",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenPlanDoesNotExist()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var trainerRole = new RoleEntity { RoleId = 1, Name = "Trainer" };
        context.Roles.Add(trainerRole);

        var trainerUser = new UserEntity
        {
            UserId = 10,
            FirstName = "Trainer",
            LastName = "Test",
            Email = "trainer@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 1,
            Role = trainerRole
        };

        context.Users.Add(trainerUser);

        context.Trainers.Add(new TrainerEntity
        {
            TrainerId = 1,
            UserId = 10,
            User = trainerUser,
            Specialization = "Strength",
            Experience = "5 years",
            Certificates = "NASM"
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);
        currentUserMock.Setup(x => x.GetRole()).Returns("Trainer");

        var notificationServiceMock = new Mock<INotificationService>();

        var handler = new UpdateTrainingPlanCommandHandler(
            context,
            currentUserMock.Object,
            notificationServiceMock.Object);

        var command = new UpdateTrainingPlanCommand
        {
            Id = 999,
            MemberId = 1,
            Name = "Plan",
            Description = "Desc",
            DurationDays = 30,
            Sessions =
            [
                new UpdateTrainingPlanSessionItemDto
                {
                    SessionId = 101,
                    DayOrder = 1
                }
            ]
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*Training plan was not found.*");
    }

    [Fact]
    public async Task Handle_ShouldThrowBusinessRuleException_WhenTrainerDoesNotOwnPlan()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var trainerRole = new RoleEntity { RoleId = 1, Name = "Trainer" };
        var memberRole = new RoleEntity { RoleId = 2, Name = "Member" };

        context.Roles.AddRange(trainerRole, memberRole);

        var trainerUser = new UserEntity
        {
            UserId = 10,
            FirstName = "Trainer",
            LastName = "Test",
            Email = "trainer@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 1,
            Role = trainerRole
        };

        var memberUser = new UserEntity
        {
            UserId = 20,
            FirstName = "John",
            LastName = "Doe",
            Email = "member@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 2,
            Role = memberRole
        };

        context.Users.AddRange(trainerUser, memberUser);

        context.Trainers.Add(new TrainerEntity
        {
            TrainerId = 1,
            UserId = 10,
            User = trainerUser,
            Specialization = "Strength",
            Experience = "5 years",
            Certificates = "NASM"
        });

        context.Members.Add(new MemberEntity
        {
            MemberId = 1,
            UserId = 20,
            User = memberUser,
            JoinedAt = DateTime.UtcNow,
            TrainingGoal = "Lose weight"
        });

        context.TrainingPlans.Add(new TrainingPlanEntity
        {
            TrainingPlanId = 100,
            MemberId = 1,
            TrainerId = 999,
            Name = "Plan 1",
            Description = "Desc",
            DurationDays = 30,
            CreatedAtUtc = DateTime.UtcNow,
            TrainingPlanSessions = new List<TrainingPlanSessionEntity>()
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);
        currentUserMock.Setup(x => x.GetRole()).Returns("Trainer");

        var notificationServiceMock = new Mock<INotificationService>();

        var handler = new UpdateTrainingPlanCommandHandler(
            context,
            currentUserMock.Object,
            notificationServiceMock.Object);

        var command = new UpdateTrainingPlanCommand
        {
            Id = 100,
            MemberId = 1,
            Name = "Plan",
            Description = "Desc",
            DurationDays = 30,
            Sessions =
            [
                new UpdateTrainingPlanSessionItemDto
                {
                    SessionId = 101,
                    DayOrder = 1
                }
            ]
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*You can update only your own training plans.*");
    }
}