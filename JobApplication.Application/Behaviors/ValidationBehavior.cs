using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace JobApplication.Application.Behaviors;

//. Control the fluent validation excpetion using the generic types for request, response
public sealed class ValidationBehavior<TRequest, TResponse> :
                                               IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        
        var validators = _validators as IValidator<TRequest>[] ?? _validators.ToArray();
        //. Validation if there is any validation exception was be added in the validation dictionary
        if (validators.Length == 0)
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var failures = new List<ValidationFailure>();

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            if (result.IsValid)
                continue;

            //. another validation in the where statement 
            failures.AddRange(result.Errors.Where(error => error is not null));
        }

        //. if after the loop ended and there are failures throw the exception
        if (failures.Count > 0)
            throw new ValidationException(failures);

        //. make the request through the fluent validation step is done or end 
        return await next();
    }
}
