using EFitness.Application.Common.Exceptions;
using EFitness.Application.Modules.Shop.Products.Commands.Create;
using EFitness.Domain.Entities;

namespace EFitness.Tests.ProductTests.UnitTests;

public class CreateProductUnitTests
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
    public async Task Handle_ShouldCreateProduct_WhenRequestIsValid()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        context.ShopProductCategories.Add(new ShopProductCategoryEntity
        {
            CategoryId = 1,
            Name = "Supplements"
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new CreateProductCommandHandler(context);

        var command = new CreateProductCommand
        {
            Name = "  Whey Protein  ",
            Description = "  High quality protein  ",
            Price = 49.99m,
            Quantity = 10,
            CategoryId = 1
        };

        // Act
        var resultId = await handler.Handle(command, CancellationToken.None);

        // Assert
        var created = await context.ShopProducts.FirstOrDefaultAsync(x => x.ProductId == resultId);

        created.Should().NotBeNull();
        created!.Name.Should().Be("Whey Protein");
        created.Description.Should().Be("High quality protein");
        created.Price.Should().Be(49.99m);
        created.Quantity.Should().Be(10);
        created.CategoryId.Should().Be(1);
        created.AdminId.Should().Be(1);
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenNameIsEmpty()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var handler = new CreateProductCommandHandler(context);

        var command = new CreateProductCommand
        {
            Name = "   ",
            Description = "Desc",
            Price = 10,
            Quantity = 5,
            CategoryId = 1
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Name is required.*");
    }

    [Fact]
    public async Task Handle_ShouldThrowConflictException_WhenProductWithSameNameExists()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        context.ShopProductCategories.Add(new ShopProductCategoryEntity
        {
            CategoryId = 1,
            Name = "Supplements"
        });

        context.ShopProducts.Add(new ShopProductEntity
        {
            ProductId = 1,
            Name = "Whey Protein",
            Description = "Desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 1,
            AdminId = 1
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new CreateProductCommandHandler(context);

        var command = new CreateProductCommand
        {
            Name = "  Whey Protein  ",
            Description = "Another desc",
            Price = 30,
            Quantity = 8,
            CategoryId = 1
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*Product with the same name already exists.*");
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenCategoryDoesNotExist()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var handler = new CreateProductCommandHandler(context);

        var command = new CreateProductCommand
        {
            Name = "Whey Protein",
            Description = "Desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 999
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Invalid CategoryId.*");
    }
}