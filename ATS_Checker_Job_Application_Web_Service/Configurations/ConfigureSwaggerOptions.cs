using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ATS_Checker_Job_Application_Web_Service.Configurations;

/// <summary>
/// Adds one Swagger document for each API version, so every version has its own page.
/// </summary>
public sealed class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;

    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
    {
        _provider = provider;
    }

    public void Configure(SwaggerGenOptions options)
    {
        foreach (ApiVersionDescription description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
        }
    }

    private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
    {
        var info = new OpenApiInfo
        {
            Title = "ATS Checker API",
            Version = description.ApiVersion.ToString(),
            Description = description.IsDeprecated
                ? "HireSense ATS Checker and job application API. This API version is deprecated."
                : "HireSense ATS Checker and job application API."
        };

        return info;
    }
}
