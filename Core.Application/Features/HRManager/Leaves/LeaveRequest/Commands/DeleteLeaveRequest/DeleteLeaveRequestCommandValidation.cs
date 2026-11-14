using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.DeleteLeaveRequest;

public class DeleteLeaveRequestCommandValidator : AbstractValidator<DeleteLeaveRequestCommand>
{
    public DeleteLeaveRequestCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}