namespace Core.Application.Common.Validation;
public static class GuidValidatorExtensions
{
    public static IRuleBuilderOptions<T, Guid> RequiredGuid<T>(
    this IRuleBuilder<T, Guid> ruleBuilder)
    => ruleBuilder
            .NotEqual(Guid.Empty).WithMessage(ValidationMessages.InvalidGuid);

    public static IRuleBuilderOptions<T, Guid?> RequiredGuid<T>(
    this IRuleBuilder<T, Guid?> ruleBuilder)
    => ruleBuilder
        .NotNull().WithMessage(ValidationMessages.Required)
        .NotEqual(Guid.Empty).WithMessage(ValidationMessages.InvalidGuid);
}
