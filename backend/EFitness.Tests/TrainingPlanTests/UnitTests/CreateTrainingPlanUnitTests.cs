using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Training.Plans.Commands.Create;
using EFitness.Domain.Entities;
using EFitness.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Tests.TrainingPlanTests.UnitTests;

public class CreateTrainingPlanUnitTests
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
    public async Task Handle_ShouldCreateTrainingPlan_WhenRequestIsValid()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var trainerRoleId = 1;
        var memberRoleId = 2;

        var trainerUserId = 10;
        var trainerId = 20;
        var memberUserId = 30;
        var memberId = 40;
        var session1Id = 101;
        var session2Id = 102;

        var trainerRole = new RoleEntity
        {
            RoleId = trainerRoleId,
            Name = "Trainer"
        };

        var memberRole = new RoleEntity
        {
            RoleId = memberRoleId,
            Name = "Member"
        };

        context.Roles.AddRange(trainerRole, memberRole);

        var trainerUser = new UserEntity
        {
            UserId = trainerUserId,
            FirstName = "Trainer",
            LastName = "Test",
            Email = "trainer@test.com",
            PasswordHash = "hashed-password",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = trainerRoleId,
            Role = trainerRole
        };

        context.Users.Add(trainerUser);

        context.Trainers.Add(new TrainerEntity
        {
            TrainerId = trainerId,
            UserId = trainerUserId,
            User = trainerUser,
            Specialization = "Strength Training",
            Experience = "5 years",
            Certificates = "NASM"
        });

        var memberUser = new UserEntity
        {
            UserId = memberUserId,
            FirstName = "Member",
            LastName = "Test",
            Email = "member@test.com",
            PasswordHash = "hashed-password",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = memberRoleId,
            Role = memberRole
        };

        context.Users.Add(memberUser);

        context.Members.Add(new MemberEntity
        {
            MemberId = memberId,
            UserId = memberUserId,
            User = memberUser,
            JoinedAt = DateTime.UtcNow,
            TrainingGoal = "Lose weight"
        });

        context.TrainerAssignments.Add(new TrainerAssignmentEntity
        {
            TrainerId = trainerId,
            MemberId = memberId,
            Status = "Active"
        });

        context.TrainingSessions.AddRange(
            new TrainingSessionEntity
            {
                SessionId = session1Id,
                Name = "Upper Body",
                Description = "Upper body training",
                DefaultDurationMinutes = 45
            },
            new TrainingSessionEntity
            {
                SessionId = session2Id,
                Name = "Leg Day",
                Description = "Leg training",
                DefaultDurationMinutes = 50
            });

        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserServiceMock = new Mock<ICurrentUserService>();
        currentUserServiceMock.Setup(x => x.GetUserId()).Returns(trainerUserId);
        currentUserServiceMock.Setup(x => x.GetRole()).Returns("Trainer");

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

        var handler = new CreateTrainingPlanCommandHandler(
            context,
            currentUserServiceMock.Object,
            notificationServiceMock.Object);

        var command = new CreateTrainingPlanCommand
        {
            MemberId = memberId,
            Name = "  Strength Plan  ",
            Description = "  4-week strength training plan  ",
            DurationDays = 28,
            Sessions =
            [
                new CreateTrainingPlanSessionItemDto
                {
                    SessionId = session1Id,
                    DayOrder = 1,
                    Notes = "  Start light  "
                },
                new CreateTrainingPlanSessionItemDto
                {
                    SessionId = session2Id,
                    DayOrder = 3,
                    Notes = null
                }
            ]
        };

        // Act
        var resultId = await handler.Handle(command, CancellationToken.None);

        // Assert
        var createdPlan = await context.TrainingPlans
            .Include(x => x.TrainingPlanSessions)
            .FirstOrDefaultAsync(x => x.TrainingPlanId == resultId);

        createdPlan.Should().NotBeNull();
        createdPlan!.MemberId.Should().Be(memberId);
        createdPlan.TrainerId.Should().Be(trainerId);
        createdPlan.Name.Should().Be("Strength Plan");
        createdPlan.Description.Should().Be("4-week strength training plan");
        createdPlan.DurationDays.Should().Be(28);

        createdPlan.TrainingPlanSessions.Should().HaveCount(2);
        createdPlan.TrainingPlanSessions.Should().Contain(x =>
            x.SessionId == session1Id &&
            x.DayOrder == 1 &&
            x.Notes == "Start light");

        createdPlan.TrainingPlanSessions.Should().Contain(x =>
            x.SessionId == session2Id &&
            x.DayOrder == 3 &&
            x.Notes == null);

        notificationServiceMock.Verify(x => x.CreateAsync(
            memberUserId,
            "New Workout Plan Assigned",
            It.Is<string>(m => m.Contains("Strength Plan")),
            EFitness.Domain.Enums.NotificationCategory.Workout,
            EFitness.Domain.Enums.NotificationPriority.High,
            "/member/workouts",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowBusinessRuleException_WhenCurrentUserIsNotTrainer()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var currentUserServiceMock = new Mock<ICurrentUserService>();
        currentUserServiceMock.Setup(x => x.GetUserId()).Returns(10);
        currentUserServiceMock.Setup(x => x.GetRole()).Returns("Member");

        var notificationServiceMock = new Mock<INotificationService>();

        var handler = new CreateTrainingPlanCommandHandler(
            context,
            currentUserServiceMock.Object,
            notificationServiceMock.Object);

        var command = new CreateTrainingPlanCommand
        {
            MemberId = 1,
            Name = "Plan",
            Description = "Desc",
            DurationDays = 30,
            Sessions =
            [
                new CreateTrainingPlanSessionItemDto
            {
                SessionId = 1,
                DayOrder = 1
            }
            ]
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*Only trainers can create training plans.*");
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTrainerProfileDoesNotExist()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var currentUserServiceMock = new Mock<ICurrentUserService>();
        currentUserServiceMock.Setup(x => x.GetUserId()).Returns(999);
        currentUserServiceMock.Setup(x => x.GetRole()).Returns("Trainer");

        var notificationServiceMock = new Mock<INotificationService>();

        var handler = new CreateTrainingPlanCommandHandler(
            context,
            currentUserServiceMock.Object,
            notificationServiceMock.Object);

        var command = new CreateTrainingPlanCommand
        {
            MemberId = 1,
            Name = "Plan",
            Description = "Desc",
            DurationDays = 30,
            Sessions =
            [
                new CreateTrainingPlanSessionItemDto
            {
                SessionId = 1,
                DayOrder = 1
            }
            ]
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*Trainer profile was not found.*");
    }
}