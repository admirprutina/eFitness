using EFitness.Application.Common.Exceptions;
using EFitness.Application.Modules.Shop.Products.Commands.Delete;
using EFitness.Domain.Entities;
using EFitness.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Tests.ProductTests.UnitTests;

public class DeleteProductUnitTests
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
    public async Task Handle_ShouldDeleteProduct_WhenProductExists()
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

        var handler = new DeleteProductCommandHandler(context);
        var command = new DeleteProductCommand { Id = 1 };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        var deleted = await context.ShopProducts.FirstOrDefaultAsync(x => x.ProductId == 1);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenProductDoesNotExist()
    {
        // Arrange
        using var context = GetInMemoryDbContext();

        var handler = new DeleteProductCommandHandler(context);
        var command = new DeleteProductCommand { Id = 999 };

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*Product not found.*");
    }
}