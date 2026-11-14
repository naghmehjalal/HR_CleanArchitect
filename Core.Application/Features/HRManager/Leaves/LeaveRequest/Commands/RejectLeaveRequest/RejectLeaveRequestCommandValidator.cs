using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.RejectLeaveRequest;

public class RejectLeaveRequestCommandValidator : AbstractValidator<RejectLeaveRequestCommand>
{
    public RejectLeaveRequestCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}

