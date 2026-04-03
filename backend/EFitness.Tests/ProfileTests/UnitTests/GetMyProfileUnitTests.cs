using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Profile.Queries.GetMyProfile;
using EFitness.Domain.Entities;

namespace EFitness.Tests.ProfileTests.UnitTests;

public class GetMyProfileUnitTests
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
    public async Task Handle_ShouldReturnProfile_WhenUserExists()
    {
        using var context = GetInMemoryDbContext();

        var memberRole = new RoleEntity { RoleId = 1, Name = "Member" };
        context.Roles.Add(memberRole);

        var user = new UserEntity
        {
            UserId = 10,
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 1,
            Role = memberRole
        };

        var member = new MemberEntity
        {
            MemberId = 100,
            UserId = 10,
            User = user,
            JoinedAt = DateTime.UtcNow,
            TrainingGoal = "Lose weight",
            Height = 180,
            Weight = 80,
            FitnessPreference = "Gym"
        };

        user.Member = member;

        context.Users.Add(user);
        context.Members.Add(member);
        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);

        var handler = new GetMyProfileQueryHandler(context, currentUserMock.Object);

        var result = await handler.Handle(new GetMyProfileQuery(), CancellationToken.None);

        result.UserId.Should().Be(10);
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
        result.Email.Should().Be("john@test.com");
        result.Role.Should().Be("Member");
        result.MemberId.Should().Be(100);
        result.TrainingGoal.Should().Be("Lose weight");
        result.Height.Should().Be(180);
        result.Weight.Should().Be(80);
        result.FitnessPreference.Should().Be("Gym");
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        using var context = GetInMemoryDbContext();

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(999);

        var handler = new GetMyProfileQueryHandler(context, currentUserMock.Object);

        Func<Task> act = async () => await handler.Handle(new GetMyProfileQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*User with ID=999 not found.*");
    }
}