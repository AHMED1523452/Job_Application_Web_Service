using System.Diagnostics;
using FluentValidation;
using JobApplication.Application.Common.Errors;
using JobApplication.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ATS_Checker_Job_Application_Web_Service.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        //. Control the fluent valdiation excpetion 
        catch (ValidationException exception)
        {
            //. serilog logging 
            _logger.LogWarning(exception, "Request validation failed for {Method} {Path}.",
                               context.Request.Method, 
                               context.Request.Path);

            var errors = exception.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(group => group.Key,
                              group => group
                              .Select(error => error.ErrorMessage)
                              .ToArray());

            await WriteProblemAsync(context, ErrorCatalog.ValidationFailed(errors));
        }
        //. this is the second layer of the validation for the domain layer
        catch (DomainValidationException exception)
        {
            _logger.LogWarning(exception,
                               "Domain validation failed for {Method} {Path}.",
                               context.Request.Method,
                               context.Request.Path);

            await WriteProblemAsync(context, ErrorCatalog.ValidationFailed(exception.Errors));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception for {Method} {Path}.",
                context.Request.Method, context.Request.Path);

            if (context.Response.HasStarted)
                throw;

            await WriteProblemAsync(context, ErrorCatalog.Unexpected());
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation(
                "Request {Method} {Path} finished with {StatusCode} in {ElapsedMilliseconds} ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, Error error)
    {
        //. first clear the response 
        context.Response.Clear();
        context.Response.StatusCode = error.StatusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = error.StatusCode,
            Title = error.Type == ErrorType.Validation 
                                          ? "Validation failed" 
                                          : "Server error",
            Detail = error.Message,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.io/{error.StatusCode}"
        };

        problem.Extensions["code"] = error.Code;
        problem.Extensions["traceId"] = context.TraceIdentifier;

        if (error.ValidationErrors is { Count: > 0 })
            problem.Extensions["errors"] = error.ValidationErrors;

        await context.Response.WriteAsJsonAsync(problem, context.RequestAborted);
    }
}
