namespace Core.Application.Common.Validation;

public static class NumericValidatorExtensions
{
    public static IRuleBuilderOptions<T, string?> NumericRules<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder
            .Must(v => string.IsNullOrEmpty(v) || v.All(c => c is >= '0' and <= '9'))
            .WithMessage(ValidationMessages.NumericOnly);

    public static IRuleBuilderOptions<T, string?> PhoneNumberRules<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder
            .Must(v => string.IsNullOrWhiteSpace(v) || IranMobileRegex.IsMatch(v))
            .WithMessage(ValidationMessages.InvalidPhoneNumber);

    private static readonly System.Text.RegularExpressions.Regex IranMobileRegex =
        new(@"^(\+98|98|0)?9[0-9]{9}$", System.Text.RegularExpressions.RegexOptions.Compiled);
}