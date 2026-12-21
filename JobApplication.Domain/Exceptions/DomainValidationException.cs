namespace JobApplication.Domain.Exceptions;

public sealed class DomainValidationException : Exception
{
    public DomainValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    { 
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
