namespace Core.Application.Common.Validation;

public static class DateValidatorExtensions
{
    public static IRuleBuilderOptions<T, DateTimeOffset> PastDate<T>(
        this IRuleBuilder<T, DateTimeOffset> ruleBuilder)
        => ruleBuilder
            .Must(d => d <= DateTimeOffset.UtcNow)
            .WithMessage(ValidationMessages.DateMustBeInPast);

    public static IRuleBuilderOptions<T, DateTimeOffset> MustBeAfter<T>(
        this IRuleBuilder<T, DateTimeOffset> ruleBuilder,
        Func<T, DateTimeOffset> otherDate)
        => ruleBuilder
            .Must((instance, date) => date > otherDate(instance))
            .WithMessage(ValidationMessages.EndDateAfterStartDate);

    public static IRuleBuilderOptions<T, DateTimeOffset?> MustBeAfter<T>(
        this IRuleBuilder<T, DateTimeOffset?> ruleBuilder,
        Func<T, DateTimeOffset> otherDate)
        => ruleBuilder
            .Must((instance, date) => !date.HasValue || date.Value > otherDate(instance))
            .WithMessage(ValidationMessages.EndDateAfterStartDate);
}