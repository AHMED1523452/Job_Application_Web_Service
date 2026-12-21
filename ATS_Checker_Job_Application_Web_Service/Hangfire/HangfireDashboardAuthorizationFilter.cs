using System.Net;
using System.Security.Cryptography;
using System.Text;
using Hangfire;
using Hangfire.Dashboard;

namespace ATS_Checker_Job_Application_Web_Service.Hangfire;

/// <summary>
/// Guards the Hangfire dashboard. Access is allowed only for:
/// 1. an authenticated user in the configured role (default: Admin),
/// 2. the configured dashboard user name and password (HTTP Basic), when both are set,
/// 3. a local request, in Development only, when it is enabled in configuration.
/// </summary>
public sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    private const string SectionName = "Hangfire:Dashboard";

    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;

    public HangfireDashboardAuthorizationFilter(IConfiguration configuration, IHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        if (AllowLocalRequests() && IsLocalRequest(httpContext))
            return true;

        if (httpContext.User.Identity?.IsAuthenticated == true &&
            httpContext.User.IsInRole(RequiredRole))
            return true;

        return HasValidBasicCredentials(httpContext);
    }

    private string RequiredRole =>
        _configuration[$"{SectionName}:RequiredRole"] is { Length: > 0 } role ? role : "Admin";

    private bool AllowLocalRequests() =>
        _environment.IsDevelopment() &&
        (_configuration.GetValue<bool?>($"{SectionName}:AllowLocalRequestsInDevelopment") ?? true);

    private static bool IsLocalRequest(HttpContext httpContext) =>
        httpContext.Connection.RemoteIpAddress is { } address &&
        IPAddress.IsLoopback(address);

    private bool HasValidBasicCredentials(HttpContext httpContext)
    {
        var configuredUser = _configuration[$"{SectionName}:Username"];
        var configuredPassword = _configuration[$"{SectionName}:Password"];

        if (string.IsNullOrWhiteSpace(configuredUser) || string.IsNullOrWhiteSpace(configuredPassword))
            return false;

        var header = httpContext.Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            return false;

        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header["Basic ".Length..].Trim()));
        }
        catch (FormatException)
        {
            return false;
        }

        var separator = decoded.IndexOf(':');
        if (separator < 0)
            return false;

        var providedUser = decoded[..separator];
        var providedPassword = decoded[(separator + 1)..];

        return FixedTimeEquals(providedUser, configuredUser)
             & FixedTimeEquals(providedPassword, configuredPassword);
    }

    private static bool FixedTimeEquals(string left, string right) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(left),
            Encoding.UTF8.GetBytes(right));
}
