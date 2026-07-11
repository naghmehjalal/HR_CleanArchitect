using Core.Application.Common.Validation;
using Core.Application.DTOs.HR.Qualifications.Degree;
using FluentValidation;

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
