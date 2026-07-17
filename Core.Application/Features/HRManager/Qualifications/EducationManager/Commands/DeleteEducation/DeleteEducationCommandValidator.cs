using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.DeleteEducation
{
    public class DeleteEducationCommandValidator :AbstractValidator<DeleteEducationCommand>
    {
        public DeleteEducationCommandValidator()
        {
            RuleFor(x => x.Id)
                .RequiredGuid();
        }
    }
}
