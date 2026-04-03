using EFitness.Application.Modules.Shop.Products.Commands.Create;

namespace EFitness.Tests.ProductTests.UnitTests;

public class CreateProductValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public async Task Validate_ShouldPass_WhenCommandIsValid()
    {
        var command = new CreateProductCommand
        {
            Name = "Protein",
            Description = "Desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 1
        };

        var result = await _validator.ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameIsEmpty()
    {
        var command = new CreateProductCommand
        {
            Name = "",
            Description = "Desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 1
        };

        var result = await _validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Name");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameIsWhitespace()
    {
        var command = new CreateProductCommand
        {
            Name = "   ",
            Description = "Desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 1
        };

        var result = await _validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Name");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenPriceIsNegative()
    {
        var command = new CreateProductCommand
        {
            Name = "Protein",
            Description = "Desc",
            Price = -1,
            Quantity = 5,
            CategoryId = 1
        };

        var result = await _validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Price");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenQuantityIsNegative()
    {
        var command = new CreateProductCommand
        {
            Name = "Protein",
            Description = "Desc",
            Price = 20,
            Quantity = -1,
            CategoryId = 1
        };

        var result = await _validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Quantity");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenCategoryIdIsInvalid()
    {
        var command = new CreateProductCommand
        {
            Name = "Protein",
            Description = "Desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 0
        };

        var result = await _validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "CategoryId");
    }
}