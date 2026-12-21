using JobApplication.Application.Common.Errors;

namespace JobApplication.Application.Patterns;

public class Result
{
    public bool IsSuccess { get; set; } = true;
    public bool IsFailure => !IsSuccess;

    public string? Message { get; set; }

    public Error? Error { get; set; }
    public IReadOnlyList<Error> Errors { get; set; } = [];

    public static Result Success(string? message = null) =>
        new() { IsSuccess = true, Message = message };

    public static Result Failure(Error error) =>
        new() { IsSuccess = false, Error = error, Message = error.Message, Errors = [error] };

    public static Result Failure(IEnumerable<Error> errors)
    {
        var list = errors.ToList();
        return new Result
        {
            IsSuccess = false,
            Error = list.FirstOrDefault(),
            Errors = list,
            Message = string.Join(" ", list.Select(error => error.Message))
        };
    }

    public static async Task<GenericResult<T>> SuccessAsync<T>(T? data, string message = "Process completed successfully.")
        => await Task.FromResult(GenericResult<T>.Success(data!, message));

    public static async Task<GenericResult<T>> FailureAsync<T>(string message)
        => await Task.FromResult(GenericResult<T>.Failure(ErrorCatalog.Failure(message)));

    public static async Task<GenericResult<T>> FailureAsync<T>(Error error)
        => await Task.FromResult(GenericResult<T>.Failure(error));
}
