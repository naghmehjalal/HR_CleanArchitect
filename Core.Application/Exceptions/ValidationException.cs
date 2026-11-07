using FluentValidation.Results;

namespace Core.Application.Exceptions;

public class ValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(ValidationResult validationResult)
        : base("یک یا چند خطای اعتبارسنجی رخ داده است.")
    {
        Errors = validationResult.Errors
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());
    }
}