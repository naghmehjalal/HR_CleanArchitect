using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree
{
    public class UpdateDegreeCommandValidator : AbstractValidator<UpdateDegreeCommand>
    {
        public UpdateDegreeCommandValidator()
        {
            RuleFor(x => x.UpdateDegreeDTO.Id).RequiredGuid();
            RuleFor(x => x.UpdateDegreeDTO.Title).NameRules();
        }
    }
}
