using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree;

public class UpdateDegreeCommandValidator : AbstractValidator<UpdateDegreeCommand>
{
    public UpdateDegreeCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();

        RuleFor(x => x.UpdateDegreeDTO)
            .NotNull()
            .WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateDegreeDTO.Title).NameRules();
            });
    }
}