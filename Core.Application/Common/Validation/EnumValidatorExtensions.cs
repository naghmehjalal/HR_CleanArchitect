namespace Core.Application.Common.Validation
{
    public static class EnumValidatorExtensions
    {
        public static IRuleBuilderOptions<T, TEnum> EnumRules<T, TEnum>(
            this IRuleBuilder<T, TEnum> ruleBuilder)
            where TEnum : struct, Enum
        {
            return ruleBuilder
                .IsInEnum()
                .WithMessage(ValidationMessages.InvalidEnum);
        }
    }
}
