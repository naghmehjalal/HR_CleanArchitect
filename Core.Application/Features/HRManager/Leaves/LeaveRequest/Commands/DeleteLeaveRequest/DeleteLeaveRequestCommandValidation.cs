using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.DeleteLeaveRequest;

public class DeleteLeaveRequestCommandValidation :AbstractValidator<DeleteLeaveRequestCommand>
{
    public DeleteLeaveRequestCommandValidation()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}
