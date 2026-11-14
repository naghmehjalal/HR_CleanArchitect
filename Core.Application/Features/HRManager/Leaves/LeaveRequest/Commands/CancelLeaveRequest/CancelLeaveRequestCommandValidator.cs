using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CancelLeaveRequest;

public class CancelLeaveRequestCommandValidator:AbstractValidator<CancelLeaveRequestCommand>
{
    public CancelLeaveRequestCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}
