
using ATS_Checker_Job_Application_Web_Service.Configurations;
using ATS_Checker_Job_Application_Web_Service.Hangfire;
using ATS_Checker_Job_Application_Web_Service.Middleware;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using ATS_Checker_Job_Application_Web_Service.RateLimiting;
using Hangfire;
using JobApplication.Application;
using JobApplication.Application.Interfaces;
using JobApplication.Infrastructure;
using JobApplication.Infrastructure.Security;
using JobApplication.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Security.Claims;
using System.Text;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//. API versioning: version comes from the URL (api/v1/...). Requests without a
//. version use the default version, so old clients keep working.
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader(); 
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});


//. (In Development only) 

// Swagger / OpenAPI: register only in Development and when not running under
// the EF CLI. When running 'dotnet ef' the command-line will contain 'ef'
// which can cause design-time host creation to load Swashbuckle types and
// fail if assembly versions don't match. Skip Swagger registration during EF runs.
var argsList = Environment.GetCommandLineArgs();
var runningEf = argsList.Any(a => a.Equals("ef", StringComparison.OrdinalIgnoreCase) || 
                                  a.IndexOf("ef", StringComparison.OrdinalIgnoreCase) >= 0);

if (!runningEf && builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {

        //. Include XML comments if the XML documentation file exists
        var xmlPath = Path.Combine(
            AppContext.BaseDirectory,
            $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml");

        //. Check if the XML documentation file exists before including it
        if (File.Exists(xmlPath))
            options.IncludeXmlComments(xmlPath);

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Enter your JWT bearer token."
        });

        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
    });

    //. One Swagger document/page for each API version (v1, and any version added later).
    builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
}

// ── 1. Clean Architecture layers ─────────────────────────────────────────────
//  AddApplication  : MediatR, FluentValidation, AutoMapper, pipeline behaviors
//  AddInfrastructure: EF Core, JWT, distributed cache, repositories and background services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ICurrentUserService, CurrentUserService>();


builder.Services.AddProblemDetails();

builder.Services.AddAppRateLimiting(builder.Configuration);


//. Cors Configuratios

var corsSettings = builder.Configuration 
    .GetSection("Cors")
    .Get<CorsOptions>()
    ?? throw new InvalidOperationException("The Cors configuration section is required.");

//. Validation on the configuration after first run or start for the project 
builder.Services.AddOptions<CorsOptions>()
       .Bind(builder.Configuration.GetSection(CorsOptions.SectionName))
       .Validate(options => options.IsValid(),
                               "CORS must define unique HTTP(S) origins and explicit methods and headers; wildcard values are not allowed.")
       .ValidateOnStart();

//. the values that will be allowed from outside 
builder.Services.AddCors(options => options.AddPolicy(CorsOptions.PolicyName, policy =>
               policy.WithHeaders(corsSettings.AllowedHeaders)
                     .WithOrigins(corsSettings.AllowedOrigins)
                     .WithMethods(corsSettings.AllowedMethods)
                     ));


//. Jwt Bearer Configurations 
var jwtOptions = builder.Configuration
                          .GetSection(JwtSettings.SectionName)
                          .Get<JwtSettings>() 
                          ?? throw new InvalidOperationException("The Jwt Settings configuration section is required.");

//. Valdiation on jwt values 
var option = builder.Services
    .AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

//.Default Scheme 
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration.GetSection(jwtOptions.Issuer).ToString(),
        ValidAudience = builder.Configuration.GetSection(jwtOptions.Audience).ToString(),
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKEY)),
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role
    };
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var adminBootstrapper = scope.ServiceProvider.GetRequiredService<AdminAccountBootstrapper>();
    await adminBootstrapper.SeedAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        //. Add one entry in the version list for each API version.
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        foreach (ApiVersionDescription description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                $"ATS Checker API {description.GroupName.ToUpperInvariant()}");
        }

        options.RoutePrefix = string.Empty; // serve Swagger UI at app root
    });
}

app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

//. The Hangfire dashboard is not public: only an Admin user, the configured
//. dashboard credentials (HTTP Basic), or a local request in Development can open it.
app.MapHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireDashboardAuthorizationFilter(builder.Configuration, app.Environment)]
});

app.MapControllers();

app.Run();

// Provide a CreateHostBuilder method so EF design-time tools can build a host
// and resolve AppDbContext without requiring a separate design-time factory class.
// Make it a public method on Program so EF tools can discover it.
public static partial class Program
{
    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((hostContext, services) =>
            {
                // Register application and infrastructure services so EF design-time can resolve DbContext
                services.AddApplication();
                services.AddInfrastructure(hostContext.Configuration);
                services.AddHttpContextAccessor();
                services.AddTransient<ICurrentUserService, CurrentUserService>();
            });
}
