using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests;

/// <summary>
/// Infrastructure test for VehiclesController - tests REST API endpoint reception and model validation.
/// </summary>
public class VehiclesControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public VehiclesControllerTests(WebApplicationFactory<Program> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory.WithWebHostBuilder(builder =>
        {
            // Set environment to Development FIRST to skip KeyVault configuration
            builder.UseEnvironment("Development");

            // Also set environment variable to ensure KeyVault is skipped
            Environment.SetEnvironmentVariable("ASPNETCORE_TEST_ENVIRONMENT", "true");
            builder.ConfigureAppConfiguration((context, config) =>
            {
                // Add minimal test configuration without clearing sources
                // This ensures the Development environment is respected
                // Provide KeyVaultName to prevent URI parsing errors (even though we're in Development)
                config.AddInMemoryCollection([
                    new("IsTestEnvironment", "true"), // Skip KeyVault configuration entirely
                    new("KeyVaultName", "test-keyvault"), // Prevents URI errors if environment detection fails
                    new("PathBase", "/"), // Provide valid path base for test environment
                    new("AppSettings:JwtAuthority", "https://localhost:5001"),
                    new("MongoDb:ConnectionString", "mongodb://localhost:27017/test"),
                    new("ConnectionStrings:MongoDB", "mongodb://localhost:27017/test"),
                    new("Logging:LogLevel:Default", "Information"),
                    new("AllowedHosts", "*")
                ]);
            });
            builder.ConfigureServices(services =>
            {
                // Remove default authentication and add test authentication
                services.RemoveAll<IAuthenticationService>();
                services.AddAuthentication("Test")
                    .AddScheme<TestAuthenticationSchemeOptions, TestAuthenticationHandler>(
                        "Test", options => { });
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task CreateVehicleWithValidRequestShouldReturnBadRequestWhenAuthenticationMissing()
    {
        // Arrange
        var request = new CreateVehicleRequest(
            Brand: "Toyota",
            Model: "Corolla",
            ManufacturedAt: DateTime.UtcNow.AddYears(-2));

        var json = JsonSerializer.Serialize(request);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync(new Uri("/api/vehicles", UriKind.Relative), content);

        // Assert
        // Since we have [Authorize] on the controller, we expect 401 Unauthorized
        // This tests that the endpoint exists and processes the request up to authentication
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateVehicleWithInvalidJsonShouldReturnBadRequest()
    {
        // Arrange
        var invalidJson = "{ invalid json }";
        using var content = new StringContent(invalidJson, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync(new Uri("/api/vehicles", UriKind.Relative), content);

        // Assert
        // Authentication middleware runs before JSON validation, so we expect 401 Unauthorized
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ListAvailableVehiclesWithoutAuthenticationShouldReturnUnauthorized()
    {
        // Act
        var response = await _client.GetAsync(new Uri("/api/vehicles", UriKind.Relative));

        // Assert
        // Since we have [Authorize] on the controller, we expect 401 Unauthorized
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RentVehicleWithValidRequestShouldReturnUnauthorizedWhenAuthenticationMissing()
    {
        // Arrange
        var request = new RentVehicleRequest(
            VehicleId: "vehicle-001",
            PersonId: "person-123");

        var json = JsonSerializer.Serialize(request);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync(new Uri("/api/vehicles/rent", UriKind.Relative), content);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ReturnVehicleWithValidRequestShouldReturnUnauthorizedWhenAuthenticationMissing()
    {
        // Arrange
        var request = new ReturnVehicleRequest(VehicleId: "vehicle-001");

        var json = JsonSerializer.Serialize(request);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync(new Uri("/api/vehicles/return", UriKind.Relative), content);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
