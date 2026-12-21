using JobApplication.Application.Common.Errors;

namespace JobApplication.Application.Patterns;

public class GenericResult<T> : Result
{
    public T? Data { get; set; }

    public static GenericResult<T> Success(T data, string? message = null) =>
        new() { IsSuccess = true, Data = data, Message = message };

    public static new GenericResult<T> Failure(Error error) =>
        new() { IsSuccess = false, Error = error, Message = error.Message, Errors = [error] };

    public static new GenericResult<T> Failure(IEnumerable<Error> errors)
    {
        var list = errors.ToList();
        return new GenericResult<T>
        {
            IsSuccess = false,
            Error = list.FirstOrDefault(),
            Errors = list,
            Message = string.Join(" ", list.Select(error => error.Message))
        };
    }

    public static new GenericResult<T> Failure(string message) =>
        new() { IsSuccess = false, Error = ErrorCatalog.Failure(message), Message = message };
}
