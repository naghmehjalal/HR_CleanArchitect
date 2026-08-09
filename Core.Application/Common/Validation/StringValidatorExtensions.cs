using static Core.Domain.Common.Constants;
namespace Core.Application.Common.Validation;
public static class StringValidatorExtensions
{
    public static IRuleBuilderOptions<T, string> RequiredString<T>(
this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEqual(string.Empty)
            .WithMessage(ValidationMessages.Required);
    }

    public static IRuleBuilderOptions<T, string> NameRules<T>(
  this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .MaximumLength(NameConsts.MaxLength)
            .WithMessage(ValidationMessages.MaxLength);
    }

    public static IRuleBuilderOptions<T, string?> DescriptionRules<T>(
      this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .MaximumLength(DescriptionConsts.MaxLength);
    }
}
