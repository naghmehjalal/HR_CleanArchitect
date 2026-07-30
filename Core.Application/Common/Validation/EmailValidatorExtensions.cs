namespace Core.Application.Common.Validation
{
    public static class EmailValidatorExtensions
    {
        public static IRuleBuilderOptions<T, string?> EmailRules<T>(
    this IRuleBuilder<T, string?> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty()
                .EmailAddress()
                .WithMessage(ValidationMessages.InvalidEmail);
        }
    }
}
