using System.Net;
using System.Net.Http.Json;

namespace EFitness.Tests.TrainingPlanTests.IntegrationTests;

public class TrainingPlanIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public TrainingPlanIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_CreateTrainingPlan_ShouldReturnForbidden_WhenUserIsMember()
    {
        // Arrange
        var client = await _factory.GetMemberClientAsync();

        var request = new
        {
            MemberId = 1,
            Name = "Integration Test Plan",
            Description = "Integration test description",
            DurationDays = 30,
            Sessions = new[]
            {
                new
                {
                    SessionId = 1,
                    DayOrder = 1,
                    Notes = "Day 1 notes"
                }
            }
        };

        // Act
        var response = await client.PostAsJsonAsync("/TrainingPlans", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    
}