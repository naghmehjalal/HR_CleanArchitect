using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.CreateDegree;

public class CreateDegreeCommandValidator : AbstractValidator<CreateDegreeCommand>
{
    public CreateDegreeCommandValidator()
    {
        RuleFor(x => x.CreateDegreeDTO)
            .NotNull()
            .WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateDegreeDTO.Title).NameRules();
            });
    }
}