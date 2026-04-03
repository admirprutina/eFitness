using EFitness.Application.Modules.Training.Plans.Commands.Create;

namespace EFitness.Tests.TrainingPlanTests.UnitTests;

public class CreateTrainingPlanValidatorTests
{
    private readonly CreateTrainingPlanCommandValidator _validator = new();

    [Fact]
    public async Task Validate_ShouldPass_WhenCommandIsValid()
    {
        // Arrange
        var command = new CreateTrainingPlanCommand
        {
            MemberId = 1,
            Name = "Strength Plan",
            Description = "Plan description",
            DurationDays = 30,
            Sessions =
            [
                new CreateTrainingPlanSessionItemDto
                {
                    SessionId = 1,
                    DayOrder = 1,
                    Notes = "Notes"
                }
            ]
        };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenMemberIdIsZero()
    {
        // Arrange
        var command = new CreateTrainingPlanCommand
        {
            MemberId = 0,
            Name = "Strength Plan",
            Description = "Plan description",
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
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "MemberId");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameIsEmpty()
    {
        // Arrange
        var command = new CreateTrainingPlanCommand
        {
            MemberId = 1,
            Name = "",
            Description = "Plan description",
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
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Name");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenDescriptionIsEmpty()
    {
        // Arrange
        var command = new CreateTrainingPlanCommand
        {
            MemberId = 1,
            Name = "Strength Plan",
            Description = "",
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
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Description");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenDurationDaysIsZero()
    {
        // Arrange
        var command = new CreateTrainingPlanCommand
        {
            MemberId = 1,
            Name = "Strength Plan",
            Description = "Plan description",
            DurationDays = 0,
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
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "DurationDays");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenSessionsAreEmpty()
    {
        // Arrange
        var command = new CreateTrainingPlanCommand
        {
            MemberId = 1,
            Name = "Strength Plan",
            Description = "Plan description",
            DurationDays = 30,
            Sessions = []
        };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Sessions");
    }
}