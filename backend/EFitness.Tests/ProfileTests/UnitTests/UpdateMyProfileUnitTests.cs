using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Profiles.Commands.Update;
using EFitness.Domain.Entities;

namespace EFitness.Tests.ProfileTests.UnitTests;

public class UpdateMyProfileUnitTests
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
    public async Task Handle_ShouldUpdateMemberFields_WhenUserIsMember()
    {
        using var context = GetInMemoryDbContext();

        var memberRole = new RoleEntity { RoleId = 1, Name = "Member" };
        context.Roles.Add(memberRole);

        var user = new UserEntity
        {
            UserId = 10,
            FirstName = "Member",
            LastName = "Test",
            Email = "member@test.com",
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
            TrainingGoal = "Old goal",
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
        currentUserMock.Setup(x => x.GetRole()).Returns("Member");

        var handler = new UpdateMyProfileCommandHandler(context, currentUserMock.Object);

        var command = new UpdateMyProfileCommand
        {
            Height = 185,
            Weight = 82,
            FitnessPreference = "Home workouts",
            TrainingGoal = "Build muscle"
        };

        await handler.Handle(command, CancellationToken.None);

        var updated = await context.Users.Include(x => x.Member).FirstAsync(x => x.UserId == 10);

        updated.Member!.Height.Should().Be(185);
        updated.Member.Weight.Should().Be(82);
        updated.Member.FitnessPreference.Should().Be("Home workouts");
        updated.Member.TrainingGoal.Should().Be("Build muscle");
    }

    [Fact]
    public async Task Handle_ShouldUpdateTrainerFields_WhenUserIsTrainer()
    {
        using var context = GetInMemoryDbContext();

        var trainerRole = new RoleEntity { RoleId = 2, Name = "Trainer" };
        context.Roles.Add(trainerRole);

        var user = new UserEntity
        {
            UserId = 20,
            FirstName = "Trainer",
            LastName = "Test",
            Email = "trainer@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 2,
            Role = trainerRole
        };

        var trainer = new TrainerEntity
        {
            TrainerId = 200,
            UserId = 20,
            User = user,
            Specialization = "Old spec",
            Experience = "Old exp",
            Certificates = "Old cert",
            Education = "Old edu"
        };

        user.Trainer = trainer;

        context.Users.Add(user);
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(20);
        currentUserMock.Setup(x => x.GetRole()).Returns("Trainer");

        var handler = new UpdateMyProfileCommandHandler(context, currentUserMock.Object);

        var command = new UpdateMyProfileCommand
        {
            Specialization = "Strength & Conditioning",
            Experience = "7 years",
            Certificates = "NASM, ACE",
            Education = "Sports Science"
        };

        await handler.Handle(command, CancellationToken.None);

        var updated = await context.Users.Include(x => x.Trainer).FirstAsync(x => x.UserId == 20);

        updated.Trainer!.Specialization.Should().Be("Strength & Conditioning");
        updated.Trainer.Experience.Should().Be("7 years");
        updated.Trainer.Certificates.Should().Be("NASM, ACE");
        updated.Trainer.Education.Should().Be("Sports Science");
    }

    [Fact]
    public async Task Handle_ShouldUpdateAdminFields_WhenUserIsAdmin()
    {
        using var context = GetInMemoryDbContext();

        var adminRole = new RoleEntity { RoleId = 3, Name = "Admin" };
        context.Roles.Add(adminRole);

        var user = new UserEntity
        {
            UserId = 30,
            FirstName = "Admin",
            LastName = "Test",
            Email = "admin@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 3,
            Role = adminRole
        };

        var admin = new AdminEntity
        {
            AdminId = 300,
            UserId = 30,
            User = user,
            Position = "Old position",
            Department = "Old department"
        };

        user.Admin = admin;

        context.Users.Add(user);
        context.Admins.Add(admin);
        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(30);
        currentUserMock.Setup(x => x.GetRole()).Returns("Admin");

        var handler = new UpdateMyProfileCommandHandler(context, currentUserMock.Object);

        var command = new UpdateMyProfileCommand
        {
            Position = "System Administrator",
            Department = "IT Operations"
        };

        await handler.Handle(command, CancellationToken.None);

        var updated = await context.Users.Include(x => x.Admin).FirstAsync(x => x.UserId == 30);

        updated.Admin!.Position.Should().Be("System Administrator");
        updated.Admin.Department.Should().Be("IT Operations");
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        using var context = GetInMemoryDbContext();

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(999);
        currentUserMock.Setup(x => x.GetRole()).Returns("Member");

        var handler = new UpdateMyProfileCommandHandler(context, currentUserMock.Object);

        var command = new UpdateMyProfileCommand
        {
            Height = 180
        };

        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*User with ID=999 not found.*");
    }

    [Fact]
    public async Task Handle_ShouldThrowBusinessRuleException_WhenRoleIsInvalid()
    {
        using var context = GetInMemoryDbContext();

        var memberRole = new RoleEntity { RoleId = 1, Name = "Member" };
        context.Roles.Add(memberRole);

        var user = new UserEntity
        {
            UserId = 10,
            FirstName = "User",
            LastName = "Test",
            Email = "user@test.com",
            PasswordHash = "hash",
            RegisteredAt = DateTime.UtcNow,
            IsActive = true,
            RoleId = 1,
            Role = memberRole
        };

        context.Users.Add(user);
        await context.SaveChangesAsync(CancellationToken.None);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(x => x.GetUserId()).Returns(10);
        currentUserMock.Setup(x => x.GetRole()).Returns("UnknownRole");

        var handler = new UpdateMyProfileCommandHandler(context, currentUserMock.Object);

        var command = new UpdateMyProfileCommand();

        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*Current user role is not allowed to update profile.*");
    }
}