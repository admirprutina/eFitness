using EFitness.Application.Common;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Training.Plans.Queries.List;
using EFitness.Domain.Entities;
using EFitness.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Tests.TrainingPlanTests.UnitTests;

public class ListTrainingPlansUnitTests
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
    public async Task Handle_ShouldReturnPlans_ForTrainer()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var trainerRole = new RoleEntity
        {
            RoleId = 1,
            Name = "Trainer"
        };

        var memberRole = new RoleEntity
        {
            RoleId = 2,
            Name = "Member"
        };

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

        context.TrainingPlans.Add(new TrainingPlanEntity
        {
            TrainingPlanId = 1,
            MemberId = 1,
            Member = member,
            TrainerId = 1,
            Trainer = trainer,
            Name = "Plan 1",
            Description = "Desc",
            DurationDays = 30,
            CreatedAtUtc = DateTime.UtcNow,
            TrainingPlanSessions = new List<TrainingPlanSessionEntity>()
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);

        var handler = new ListTrainingPlansQueryHandler(
            context,
            currentUserMock.Object);

        var query = new ListTrainingPlansQuery
        {
            Paging = new PageRequest { Page = 1, PageSize = 10 }
        };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items.First().Name.Should().Be("Plan 1");
        result.Items.First().MemberFullName.Should().Be("John Doe");
    }
}