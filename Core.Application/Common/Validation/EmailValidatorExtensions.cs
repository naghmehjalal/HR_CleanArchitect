using static Core.Domain.Common.Constants;
namespace Core.Application.Common.Validation;

public static class EmailValidatorExtensions
{
    public static IRuleBuilderOptions<T, string?> EmailRules<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder
            .EmailAddress().WithMessage(ValidationMessages.InvalidEmail)
            .MaximumLength(EmailConsts.MaxLength).WithMessage(ValidationMessages.InvalidEmail);
}