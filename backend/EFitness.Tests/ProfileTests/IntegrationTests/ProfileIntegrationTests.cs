using System.Net;
using System.Net.Http.Json;

namespace EFitness.Tests.ProfileTests.IntegrationTests;

public class ProfileIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ProfileIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_MyProfile_ShouldReturnOk_WhenUserIsAuthenticated()
    {
        // Arrange
        var client = await _factory.GetMemberClientAsync();

        // Act
        var response = await client.GetAsync("/api/Profile/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Put_MyProfile_ShouldReturnNoContent_WhenUserIsMember()
    {
        // Arrange
        var client = await _factory.GetMemberClientAsync();

        var request = new
        {
            height = 181,
            weight = 79,
            fitnessPreference = "Gym",
            trainingGoal = "Build muscle"
        };

        // Act
        var response = await client.PutAsJsonAsync("/api/Profile/me", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Put_MyProfile_ShouldReturnNoContent_WhenUserIsTrainer()
    {
        // Arrange
        var client = await _factory.GetTrainerClientAsync();

        var request = new
        {
            specialization = "Strength Training",
            experience = "6 years",
            certificates = "NASM, ISSA",
            education = "Kinesiology"
        };

        // Act
        var response = await client.PutAsJsonAsync("/api/Profile/me", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    
}