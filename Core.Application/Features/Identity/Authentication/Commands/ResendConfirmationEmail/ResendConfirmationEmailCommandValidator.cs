using Core.Application.Common.Validation;
using Core.Application.Features.Identity.Authentication.Commands.ResendConfirmationEmail;

public class ResendConfirmationEmailCommandValidator : AbstractValidator<ResendConfirmationEmailCommand>
{
    public ResendConfirmationEmailCommandValidator()
    {
        RuleFor(x => x.ResendConfirmationEmailDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.ResendConfirmationEmailDTO.Email)
                    .NotEmpty().WithMessage(ValidationMessages.Required)
                    .EmailAddress().WithMessage("فرمت ایمیل معتبر نیست.");
            });
    }
}