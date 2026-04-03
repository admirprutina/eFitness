using System.Net;
using System.Net.Http.Json;

namespace EFitness.Tests.ProductTests.IntegrationTests;

public class ProductsCommandIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ProductsCommandIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_CreateProduct_ShouldReturnForbidden_WhenUserIsMember()
    {
        // Arrange
        var client = await _factory.GetMemberClientAsync();

        var request = new
        {
            Name = "Integration Product",
            Description = "Desc",
            Price = 20,
            Quantity = 5,
            CategoryId = 1
        };

        // Act
        var response = await client.PostAsJsonAsync("/Products", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Put_UpdateProduct_ShouldReturnForbidden_WhenUserIsMember()
    {
        // Arrange
        var client = await _factory.GetMemberClientAsync();

        var request = new
        {
            Name = "Updated Product",
            Description = "Updated desc",
            Price = 30,
            Quantity = 8,
            CategoryId = 1
        };

        // Act
        var response = await client.PutAsJsonAsync("/Products/1", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Delete_Product_ShouldReturnForbidden_WhenUserIsMember()
    {
        // Arrange
        var client = await _factory.GetMemberClientAsync();

        // Act
        var response = await client.DeleteAsync("/Products/1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}