using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;

public class DeleteLeaveTypeCommandValidation :AbstractValidator<DeleteLeaveTypeCommand>
{
    public DeleteLeaveTypeCommandValidation()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}
