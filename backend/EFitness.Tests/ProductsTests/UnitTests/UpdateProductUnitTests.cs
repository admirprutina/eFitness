using EFitness.Application.Common.Exceptions;
using EFitness.Application.Modules.Shop.Products.Commands.Update;
using EFitness.Domain.Entities;
using EFitness.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Tests.ProductTests.UnitTests;

public class UpdateProductUnitTests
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
    public async Task Handle_ShouldUpdateProduct_WhenRequestIsValid()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        context.ShopProductCategories.AddRange(
            new ShopProductCategoryEntity
            {
                CategoryId = 1,
                Name = "Supplements"
            },
            new ShopProductCategoryEntity
            {
                CategoryId = 2,
                Name = "Equipment"
            });

        context.ShopProducts.Add(new ShopProductEntity
        {
            ProductId = 1,
            Name = "Protein",
            Description = "Old desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 1,
            AdminId = 1
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateProductCommandHandler(context);

        var command = new UpdateProductCommand
        {
            Id = 1,
            Name = "  Creatine  ",
            Description = "  Updated desc  ",
            Price = 35,
            Quantity = 12,
            CategoryId = 2
        };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        var updated = await context.ShopProducts.FirstOrDefaultAsync(x => x.ProductId == 1);

        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Creatine");
        updated.Description.Should().Be("Updated desc");
        updated.Price.Should().Be(35);
        updated.Quantity.Should().Be(12);
        updated.CategoryId.Should().Be(2);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenProductDoesNotExist()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var handler = new UpdateProductCommandHandler(context);

        var command = new UpdateProductCommand
        {
            Id = 999,
            Name = "Creatine",
            Description = "Desc",
            Price = 30,
            Quantity = 5,
            CategoryId = 1
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*Product (ID=999) not found.*");
    }

    [Fact]
    public async Task Handle_ShouldThrowConflictException_WhenAnotherProductWithSameNameExists()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        context.ShopProductCategories.Add(new ShopProductCategoryEntity
        {
            CategoryId = 1,
            Name = "Supplements"
        });

        context.ShopProducts.AddRange(
            new ShopProductEntity
            {
                ProductId = 1,
                Name = "Protein",
                Description = "Desc",
                Price = 20,
                Quantity = 5,
                CategoryId = 1,
                AdminId = 1
            },
            new ShopProductEntity
            {
                ProductId = 2,
                Name = "Creatine",
                Description = "Desc",
                Price = 25,
                Quantity = 7,
                CategoryId = 1,
                AdminId = 1
            });

        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateProductCommandHandler(context);

        var command = new UpdateProductCommand
        {
            Id = 1,
            Name = "Creatine",
            Description = "Updated",
            Price = 30,
            Quantity = 10,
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

        context.ShopProductCategories.Add(new ShopProductCategoryEntity
        {
            CategoryId = 1,
            Name = "Supplements"
        });

        context.ShopProducts.Add(new ShopProductEntity
        {
            ProductId = 1,
            Name = "Protein",
            Description = "Desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 1,
            AdminId = 1
        });

        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateProductCommandHandler(context);

        var command = new UpdateProductCommand
        {
            Id = 1,
            Name = "Creatine",
            Description = "Updated",
            Price = 35,
            Quantity = 10,
            CategoryId = 999
        };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Invalid CategoryId.*");
    }
}