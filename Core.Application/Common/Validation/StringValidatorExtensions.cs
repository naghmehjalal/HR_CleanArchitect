using static Core.Domain.Common.Constants;

namespace Core.Application.Common.Validation;

public static class StringValidatorExtensions
{
    public static IRuleBuilderOptions<T, string?> RequiredString<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage(ValidationMessages.Required);

   public static IRuleBuilderOptions<T, string?> NameRules<T>(
    this IRuleBuilder<T, string?> ruleBuilder)
    => ruleBuilder
        .MinimumLength(NameConsts.MinLength).WithMessage(ValidationMessages.MinLength)
        .MaximumLength(NameConsts.MaxLength).WithMessage(ValidationMessages.MaxLength);

    public static IRuleBuilderOptions<T, string?> DescriptionRules<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder
            .MaximumLength(DescriptionConsts.MaxLength)
            .WithMessage(ValidationMessages.MaxLength);

    public static IRuleBuilderOptions<T, string?> AddressRules<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder
            .MaximumLength(AddressConsts.MaxLength)
            .WithMessage(ValidationMessages.MaxLength);
}