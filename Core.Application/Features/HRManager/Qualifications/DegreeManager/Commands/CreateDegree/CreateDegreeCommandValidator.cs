using Core.Application.Common.Validation;
using FluentValidation;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.CreateDegree
{
    public class CreateDegreeCommandValidator : AbstractValidator<CreateDegreeCommand>
    {
        public CreateDegreeCommandValidator()
        {
            RuleFor(x => x.CreateDegreeDTO)
               .NotNull()
               .WithMessage(ValidationMessages.Required);

            RuleFor(x => x.CreateDegreeDTO.Title)
                    .NameRules();
        }
    }
}
