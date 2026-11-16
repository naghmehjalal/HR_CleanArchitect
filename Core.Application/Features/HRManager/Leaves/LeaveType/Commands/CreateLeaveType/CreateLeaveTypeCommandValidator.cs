using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.CreateLeaveType;

public class CreateLeaveTypeCommandValidator : AbstractValidator<CreateLeaveTypeCommand>
{
    public CreateLeaveTypeCommandValidator()
    {
        RuleFor(x => x.CreateLeaveTypeDTO)
            .NotNull()
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateLeaveTypeDTO.Name).NameRules();
                RuleFor(x => x.CreateLeaveTypeDTO.Description).DescriptionRules();
            });
    }
}