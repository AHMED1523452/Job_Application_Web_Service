using JobApplication.Application.Common.Errors;
using JobApplication.Application.Patterns;
using Microsoft.AspNetCore.Mvc;

namespace ATS_Checker_Job_Application_Web_Service.Extensions;

public static class ResultExtensions
{
    private const string ProblemContentType = "application/problem+json";

    public static ActionResult ToActionResult(this Result result, ControllerBase controller)
    {
        if (result.IsSuccess)
            return controller.Ok(result);

        return BuildProblem(result, controller);
    }

    public static ActionResult ToActionResult<TData>(this GenericResult<TData> result, ControllerBase controller)
    {
        if (result.IsSuccess)
            return controller.Ok(result);

        return BuildProblem(result, controller);
    }

    public static ActionResult ToCreatedResult<TData>(
        this GenericResult<TData> result,
        ControllerBase controller,
        string actionName,
        object? routeValues = null)
    {
        if (!result.IsSuccess)
            return BuildProblem(result, controller);

        return controller.CreatedAtAction(actionName, routeValues, result);
    }

    private static ObjectResult BuildProblem(Result result, ControllerBase controller)
    {
        var error = result.Error ?? ErrorCatalog.Failure(result.Message);
        var statusCode = error.StatusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = TitleFor(error.Type),
            Detail = error.Message,
            Instance = controller.HttpContext.Request.Path,
            Type = $"https://httpstatuses.io/{statusCode}"
        };

        problem.Extensions["code"] = error.Code;
        problem.Extensions["traceId"] = controller.HttpContext.TraceIdentifier;

        if (error.ValidationErrors is { Count: > 0 })
            problem.Extensions["errors"] = error.ValidationErrors;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode,
            ContentTypes = { ProblemContentType }
        };
    }

    private static string TitleFor(ErrorType type) => type switch
    {
        ErrorType.Validation => "Validation failed",
        ErrorType.BadRequest => "Bad request",
        ErrorType.Unauthorized => "Unauthorized",
        ErrorType.Forbidden => "Forbidden",
        ErrorType.NotFound => "Not found",
        ErrorType.Conflict => "Conflict",
        ErrorType.Unexpected => "Server error",
        _ => "Request failed"
    };
}
