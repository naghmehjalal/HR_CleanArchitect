using Core.Application.Common.Validation;
using FluentValidation;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.DeleteDegree
{
    public class DeleteDegreeCommandValidator : AbstractValidator<DeleteDegreeCommand>
    {
        public DeleteDegreeCommandValidator()
        {
            RuleFor(x => x.Id)
                .RequiredGuid();
        }
    }
}
