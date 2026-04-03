using EFitness.Application.Modules.Auth.Login;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EFitness.Tests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTests");
    }

   
    private async Task<HttpClient> GetClientAsync(string email, string password)
    {
        var client = CreateClient();

        var loginRequest = new
        {
            Email = email,
            Password = password
        };

        var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        response.EnsureSuccessStatusCode();

        var loginResponse = await response.Content.ReadFromJsonAsync<LoginCommandDto>();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", loginResponse!.AccessToken);

        return client;
    }

    // ADMIN
    public Task<HttpClient> GetAdminClientAsync()
        => GetClientAsync("test@efitness.com", "Test123!");

    // MEMBER
    public Task<HttpClient> GetMemberClientAsync()
        => GetClientAsync("test.member@efitness.com", "Test123!");

    // TRAINER
    public Task<HttpClient> GetTrainerClientAsync()
        => GetClientAsync("test.trainer@efitness.com", "Test123!");
}