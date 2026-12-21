namespace ATS_Checker_Job_Application_Web_Service.RateLimiting;

public static class RateLimitPolicies
{
    public const string Auth = "Auth";
    public const string Recruiter = "Recruiter";
    public const string Upload = "Upload";
    public const string Users = "Users";
}

public sealed class RateLimitPolicySettings
{
    public int PermitLimit { get; set; } = 100;
    public int WindowSeconds { get; set; } = 60;
    public int QueueLimit { get; set; }
}

public sealed class RateLimitingSettings
{
    public const string SectionName = "RateLimiting";

    public RateLimitPolicySettings Global { get; set; } = new() { PermitLimit = 100, WindowSeconds = 60, QueueLimit = 10 };
    public RateLimitPolicySettings Auth { get; set; } = new() { PermitLimit = 10, WindowSeconds = 60 };
    public RateLimitPolicySettings Recruiter { get; set; } = new() { PermitLimit = 60, WindowSeconds = 60 };
    public RateLimitPolicySettings Upload { get; set; } = new() { PermitLimit = 5, WindowSeconds = 60 };
    public RateLimitPolicySettings Users { get; set; } = new() { PermitLimit = 30, WindowSeconds = 60 };
}
