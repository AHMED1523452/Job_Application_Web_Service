namespace JobApplication.Application.Patterns;

public class PaginatedResult<T> : Result
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public PaginationMetadata Pagination { get; set; } = new PaginationMetadata();

    public static PaginatedResult<T> Success(IEnumerable<T> items, PaginationMetadata pagination,
        string? message = null) =>
        new() { IsSuccess = true, Items = items, Pagination = pagination, Message = message };

    public static new PaginatedResult<T> Failure(Common.Errors.Error error) =>
        new() { IsSuccess = false, Error = error, Message = error.Message, Errors = [error] };
}
