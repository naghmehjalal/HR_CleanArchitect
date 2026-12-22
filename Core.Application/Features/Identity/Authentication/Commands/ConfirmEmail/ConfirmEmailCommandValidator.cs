using Core.Application.Common.Validation;
namespace Core.Application.Features.Identity.Authentication.Commands.ConfirmEmail;

public class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator()
    {
        RuleFor(x => x.ConfirmEmailDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.ConfirmEmailDTO.UserId).RequiredGuid();
                RuleFor(x => x.ConfirmEmailDTO.Token)
                    .NotEmpty().WithMessage(ValidationMessages.Required);
            });
    }
}
