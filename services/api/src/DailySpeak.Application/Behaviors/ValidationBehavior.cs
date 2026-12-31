using DailySpeak.Application.DTOs.Response;
using DailySpeak.Domain.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System.Net;

namespace DailySpeak.Application.Behaviors;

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
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Count > 0)
            {
                var details = failures
                    .Select(f => new ApiErrorDetail(ToCamelCase(f.PropertyName), f.ErrorMessage))
                    .ToList();

                var errorsString = string.Join("; ", details.Select(d => $"{d.Field}: {d.Message}"));
                throw new DomainException("Validation failed. " + errorsString, (int)HttpStatusCode.BadRequest, details);
            }
        }

        return await next();
    }

    private static string ToCamelCase(string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            return string.Empty;
        }

        var parts = propertyName.Split('.', StringSplitOptions.RemoveEmptyEntries);
        return string.Join('.', parts.Select(p =>
            p.Length == 1 ? p.ToLowerInvariant() : char.ToLowerInvariant(p[0]) + p[1..]));
    }
}
