using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CancelLeaveRequest;

public class CancelLeaveRequestCommandHandler(
    ILeaveRequestRepository leaveRequestRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<CancelLeaveRequestCommand, Result>
{
    public async Task<Result> Handle(
        CancelLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await leaveRequestRepository.GetByIdAsync(
            request.Id, cancellationToken);
        if (leaveRequest is null)
            return Result.Failure(Error.NotFoundById("LeaveRequest", request.Id));

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime);

        if (!leaveRequest.TryCancel(today))
            return Result.Failure(Error.Conflict(
                "Status", "این درخواست قابل لغو نیست. فقط درخواست «در انتظار» یا مرخصی تأییدشده‌ای که هنوز شروع نشده قابل لغو است."));

        await leaveRequestRepository.UpdateAsync(leaveRequest, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}