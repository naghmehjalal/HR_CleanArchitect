using Core.Application.Contracts;
using Core.Domain.Enums;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.DeleteLeaveRequest;

public class DeleteLeaveRequestCommandHandler(
    ILeaveRequestRepository leaveRequestRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteLeaveRequestCommand, Result>
{
    public async Task<Result> Handle(
        DeleteLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await leaveRequestRepository.GetByIdAsync(
            request.Id, cancellationToken);
        if (leaveRequest is null)
            return Result.Failure(Error.NotFoundById("LeaveRequest", request.Id));

        if (leaveRequest.Status is not (LeaveRequestStatus.Pending or LeaveRequestStatus.Cancelled))
            return Result.Failure(Error.Conflict(
                "Status", "فقط درخواست «در انتظار» یا «لغوشده» قابل حذف است."));

        await leaveRequestRepository.DeleteAsync(leaveRequest, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}