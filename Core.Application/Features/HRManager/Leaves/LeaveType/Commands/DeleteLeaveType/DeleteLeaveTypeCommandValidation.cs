using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;

public class DeleteLeaveTypeCommandValidator : AbstractValidator<DeleteLeaveTypeCommand>
{
    public DeleteLeaveTypeCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}