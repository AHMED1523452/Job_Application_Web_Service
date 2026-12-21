using System.Security.Claims;
using System.Threading.RateLimiting;
using JobApplication.Application.Common.Errors;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;

namespace ATS_Checker_Job_Application_Web_Service.RateLimiting;

public static class RateLimitingSetup
{
    public static IServiceCollection AddAppRateLimiting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(RateLimitingSettings.SectionName)
            .Get<RateLimitingSettings>() ?? new RateLimitingSettings();

        services.Configure<RateLimitingSettings>(
            configuration.GetSection(RateLimitingSettings.SectionName));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                FixedWindow(settings.Global, ClientKey(httpContext)));

            AddPolicy(options, RateLimitPolicies.Auth, settings.Auth,
                httpContext => ClientKey(httpContext));

            AddPolicy(options, RateLimitPolicies.Recruiter, settings.Recruiter,
                httpContext => UserKey(httpContext));

            AddPolicy(options, RateLimitPolicies.Upload, settings.Upload,
                httpContext => UserKey(httpContext));

            AddPolicy(options, RateLimitPolicies.Users, settings.Users,
                httpContext => UserKey(httpContext));

            options.OnRejected = async (context, cancellationToken) =>
            {
                var error = ErrorCatalog.RateLimitExceeded;
                var httpContext = context.HttpContext;

                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    httpContext.Response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString();

                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                httpContext.Response.ContentType = "application/problem+json";

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status429TooManyRequests,
                    Title = "Too many requests",
                    Detail = error.Message,
                    Instance = httpContext.Request.Path,
                    Type = "https://httpstatuses.io/429"
                };
                problem.Extensions["code"] = error.Code;
                problem.Extensions["traceId"] = httpContext.TraceIdentifier;

                await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            };
        });

        return services;
    }

    private static void AddPolicy(
        RateLimiterOptions options,
        string name,
        RateLimitPolicySettings policy,
        Func<HttpContext, string> partitionKey)
    {
        options.AddPolicy(name, httpContext =>
            FixedWindow(policy, partitionKey(httpContext)));
    }

    private static RateLimitPartition<string> FixedWindow(RateLimitPolicySettings policy, string key) =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: key,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = policy.PermitLimit <= 0 ? 1 : policy.PermitLimit,
                Window = TimeSpan.FromSeconds(policy.WindowSeconds <= 0 ? 60 : policy.WindowSeconds),
                QueueLimit = policy.QueueLimit,
                AutoReplenishment = true
            });

    private static string ClientKey(HttpContext httpContext) =>
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown-client";

    private static string UserKey(HttpContext httpContext) =>
        httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? httpContext.Connection.RemoteIpAddress?.ToString()
        ?? "unknown-client";
}
