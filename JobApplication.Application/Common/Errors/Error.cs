namespace JobApplication.Application.Common.Errors;

public sealed class Error
{
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }
    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; }
    public int StatusCode => Type.ToStatusCode();

    public Error(string code, string message, ErrorType type,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
    {
        Code = code;
        Message = message;
        Type = type;
        ValidationErrors = validationErrors;
    }

    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    public override string ToString() => $"{Code}: {Message}";
}
