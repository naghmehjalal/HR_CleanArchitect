using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.UpdateLeaveType;

public class UpdateLeaveTypeCommandValidator : AbstractValidator<UpdateLeaveTypeCommand>
{
    public UpdateLeaveTypeCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();

        RuleFor(x => x.UpdateLeaveTypeDTO)
            .NotNull()
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateLeaveTypeDTO.Name).NameRules();
                RuleFor(x => x.UpdateLeaveTypeDTO.Description).DescriptionRules();
            });
    }
}