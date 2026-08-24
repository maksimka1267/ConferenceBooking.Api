using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace ConferenceBooking.Api.Helpers;

/// <summary>
/// Lightweight API key authentication. Suitable for a service-to-service / admin API surface
/// where full user identity management is out of scope. Clients must send the configured
/// header (default: X-Api-Key) with a value matching Security:ApiKey from configuration.
/// </summary>
public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
    public const string SchemeName = "ApiKey";
    public const string HeaderName = "X-Api-Key";
}

public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationOptions>
{
    private readonly IConfiguration _configuration;

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IConfiguration configuration)
        : base(options, logger, encoder)
    {
        _configuration = configuration;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ApiKeyAuthenticationOptions.HeaderName, out var providedKey))
        {
            return Task.FromResult(AuthenticateResult.Fail("Missing API key header."));
        }

        var configuredKey = _configuration["Security:ApiKey"];

        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            // Fail closed: if no key is configured, nobody can authenticate via this scheme.
            return Task.FromResult(AuthenticateResult.Fail("API key authentication is not configured."));
        }

        if (!CryptographicOperations.FixedTimeEquals(providedKey.ToString(), configuredKey))
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid API key."));
        }

        var identity = new ClaimsIdentity(ApiKeyAuthenticationOptions.SchemeName);
        identity.AddClaim(new Claim(ClaimTypes.Name, "ApiKeyClient"));

        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, ApiKeyAuthenticationOptions.SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

internal static class CryptographicOperations
{
    // Constant-time string comparison to avoid timing attacks on the API key.
    public static bool FixedTimeEquals(string a, string b)
    {
        var bytesA = System.Text.Encoding.UTF8.GetBytes(a);
        var bytesB = System.Text.Encoding.UTF8.GetBytes(b);

        return System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(bytesA, bytesB);
    }
}
