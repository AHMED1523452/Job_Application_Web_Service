namespace JobApplication.Application.Common.Errors;

public enum ErrorType
{
    None = 0,
    Validation = 1,
    BadRequest = 2,
    Unauthorized = 3,
    Forbidden = 4,
    NotFound = 5,
    Conflict = 6,
    Failure = 7,
    Unexpected = 8
}

public static class ErrorTypeExtensions
{
    public static int ToStatusCode(this ErrorType errorType) => errorType switch
    {
        ErrorType.None => 200,
        ErrorType.Validation => 400,
        ErrorType.BadRequest => 400,
        ErrorType.Failure => 400,
        ErrorType.Unauthorized => 401,
        ErrorType.Forbidden => 403,
        ErrorType.NotFound => 404,
        ErrorType.Conflict => 409,
        ErrorType.Unexpected => 500,
        _ => 500
    };
}
