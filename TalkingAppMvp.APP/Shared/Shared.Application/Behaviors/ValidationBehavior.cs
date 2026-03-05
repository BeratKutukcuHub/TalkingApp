using FluentValidation;
using MediatR;

namespace TalkingAppMvp.App.Shared.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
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
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();


        Dictionary<string, string>? Errors;
        if (failures.Any())
        {
            Errors = new Dictionary<string, string>();
            foreach(var failure in failures)
            {
                Errors.Add(failure.PropertyName, failure.ErrorMessage);
            }
            throw new Shared.Domain.Exceptions.ValidationException(
                Errors,
                nameof(ValidationBehavior<TRequest, TResponse>),
                nameof(Handle)
            );
        }

        return await next();
    }
}
