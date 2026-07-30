using System.Linq.Expressions;

namespace Core.Application.Common.Validation
{
    public static class DateValidatorExtensions
    {
        public static IRuleBuilderOptions<T, DateTimeOffset> PastDate<T>(
    this IRuleBuilder<T, DateTimeOffset> ruleBuilder)
        {
            return ruleBuilder
                .LessThan(DateTimeOffset.Now);
        }

        public static IRuleBuilderOptions<T, DateTimeOffset> MustBeAfter<T>(
     this IRuleBuilder<T, DateTimeOffset> ruleBuilder,
     Expression<Func<T, DateTimeOffset>> otherDate)
        {
            return ruleBuilder
                .GreaterThan(otherDate)
                .WithMessage(ValidationMessages.EndDateAfterStartDate);
        }

        public static IRuleBuilderOptions<T, DateTimeOffset?> MustBeAfter<T>(
    this IRuleBuilder<T, DateTimeOffset?> ruleBuilder,
    Func<T, DateTimeOffset> otherDate)
        {
            return ruleBuilder
                .Must((instance, endDate) =>
                    !endDate.HasValue || endDate.Value > otherDate(instance))
                .WithMessage(ValidationMessages.EndDateAfterStartDate);
        }
    }
}
