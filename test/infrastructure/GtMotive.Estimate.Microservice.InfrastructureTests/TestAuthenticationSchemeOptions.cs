using Microsoft.AspNetCore.Authentication;

namespace GtMotive.Estimate.Microservice.InfrastructureTests;

/// <summary>
/// Test authentication scheme options.
/// </summary>
internal sealed class TestAuthenticationSchemeOptions : AuthenticationSchemeOptions
{
    /// <summary>
    /// Gets or sets test user identifier.
    /// </summary>
    public string TestUserId { get; set; } = "test-user";
}
