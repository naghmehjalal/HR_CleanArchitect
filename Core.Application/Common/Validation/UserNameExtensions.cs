namespace Core.Application.Common.Validation;

public static class UserNameExtensions
{
    public static IRuleBuilderOptions<T, string> UserNameRules<T>(
    this IRuleBuilderInitial<T, string> rule)
    => rule
        .Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage(ValidationMessages.Required)
        .Length(3, 50).WithMessage(ValidationMessages.BetweenLength)
        .Matches("^[a-zA-Z0-9._-]+$").WithMessage(ValidationMessages.UserNameInvalidCharacters);
}
