using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.ApproveLeaveRequest;

public class ApproveLeaveRequestCommandHandler(
    ILeaveRequestRepository leaveRequestRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveLeaveRequestCommand, Result>
{
    public async Task<Result> Handle(
        ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await leaveRequestRepository.GetByIdAsync(
            request.Id, cancellationToken);
        if (leaveRequest is null)
            return Result.Failure(Error.NotFoundById("LeaveRequest", request.Id));

        if (!leaveRequest.TryApprove())
            return Result.Failure(Error.Conflict(
                "Status", "فقط درخواست «در انتظار» قابل تأیید است."));

        await leaveRequestRepository.UpdateAsync(leaveRequest, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}