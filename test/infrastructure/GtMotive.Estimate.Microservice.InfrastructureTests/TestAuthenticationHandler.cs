using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GtMotive.Estimate.Microservice.InfrastructureTests;

/// <summary>
/// Test authentication handler for bypassing real authentication in tests.
/// </summary>
internal sealed class TestAuthenticationHandler : AuthenticationHandler<TestAuthenticationSchemeOptions>
{
    public TestAuthenticationHandler(
        IOptionsMonitor<TestAuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Always return unauthorized for these specific infrastructure tests
        // This allows us to test the authorization behavior properly
        return Task.FromResult(AuthenticateResult.NoResult());
    }
}
