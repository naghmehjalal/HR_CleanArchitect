using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.RejectLeaveRequest
{
    public class RejectLeaveRequestCommandHandler(
     ILeaveRequestRepository leaveRequestRepository,
     IUnitOfWork unitOfWork) : IRequestHandler<RejectLeaveRequestCommand, Result>
    {
        public async Task<Result> Handle(
            RejectLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var leaveRequest = await leaveRequestRepository.GetByIdAsync(
                request.Id, cancellationToken);
            if (leaveRequest is null)
                return Result.Failure(Error.NotFoundById("LeaveRequest", request.Id));

            if (!leaveRequest.TryReject())
                return Result.Failure(Error.Conflict(
                    "Status", "فقط درخواست «در انتظار» قابل رد است"));

            await leaveRequestRepository.UpdateAsync(leaveRequest, cancellationToken);
            await unitOfWork.SaveAsync(cancellationToken);

            return Result.Success();
        }
    }

}

