using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Training.Plans.Commands.Delete;
using EFitness.Domain.Entities;

namespace EFitness.Tests.TrainingPlanTests.UnitTests;

public class DeleteTrainingPlanUnitTests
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
    public async Task Handle_ShouldDeleteTrainingPlan_WhenTrainerOwnsPlan()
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

        var trainer = new TrainerEntity
        {
            TrainerId = 1,
            UserId = 10,
            User = trainerUser,
            Specialization = "Strength",
            Experience = "5 years",
            Certificates = "NASM"
        };

        context.Trainers.Add(trainer);

        context.TrainingPlans.Add(new TrainingPlanEntity
        {
            TrainingPlanId = 100,
            MemberId = 1,
            TrainerId = 1,
            Name = "Plan 1",
            Description = "Desc",
            DurationDays = 30,
            CreatedAtUtc = DateTime.UtcNow
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);
        currentUserMock.Setup(x => x.GetRole()).Returns("Trainer");

        var handler = new DeleteTrainingPlanCommandHandler(
            context,
            currentUserMock.Object);

        var command = new DeleteTrainingPlanCommand
        {
            Id = 100
        };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        var deletedPlan = await context.TrainingPlans
            .FirstOrDefaultAsync(x => x.TrainingPlanId == 100);

        deletedPlan.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldThrowBusinessRuleException_WhenCurrentUserIsNotTrainer()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);
        currentUserMock.Setup(x => x.GetRole()).Returns("Member");

        var handler = new DeleteTrainingPlanCommandHandler(
            context,
            currentUserMock.Object);

        var command = new DeleteTrainingPlanCommand
        {
            Id = 100
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*Only trainers can delete training plans.*");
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

        var handler = new DeleteTrainingPlanCommandHandler(
            context,
            currentUserMock.Object);

        var command = new DeleteTrainingPlanCommand
        {
            Id = 999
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

        context.TrainingPlans.Add(new TrainingPlanEntity
        {
            TrainingPlanId = 100,
            MemberId = 1,
            TrainerId = 999,
            Name = "Plan 1",
            Description = "Desc",
            DurationDays = 30,
            CreatedAtUtc = DateTime.UtcNow
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);
        currentUserMock.Setup(x => x.GetRole()).Returns("Trainer");

        var handler = new DeleteTrainingPlanCommandHandler(
            context,
            currentUserMock.Object);

        var command = new DeleteTrainingPlanCommand
        {
            Id = 100
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*You can delete only your own training plans.*");
    }
}