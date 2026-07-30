namespace Core.Application.Common.Validation;
public static class NumericValidatorExtensions
{
    public static IRuleBuilderOptions<T, string> NumericRules<T>(
this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .Matches(@"^\d+$")
            .WithMessage(ValidationMessages.NumericOnly);
    }

    public static IRuleBuilderOptions<T, string?> PhoneNumberRules<T>(
    this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .Matches(@"^(\+98|98|0)?9\d{9}$")
            .WithMessage(ValidationMessages.InvalidPhoneNumber);
    }
}
