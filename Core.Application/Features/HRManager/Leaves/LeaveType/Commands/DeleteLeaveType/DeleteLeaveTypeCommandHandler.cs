using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;

public class DeleteLeaveTypeCommandHandler(
    ILeaveTypeRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLeaveTypeCommand, Result>
{
    public async Task<Result> Handle(
        DeleteLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        var leaveType = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (leaveType is null)
            return Result.Failure(Error.NotFoundById("LeaveType", request.Id));

        if (await repository.HasLeaveRequestsAsync(request.Id, cancellationToken))
            return Result.Failure(
                Error.Conflict("LeaveType.InUse", "این نوع مرخصی در درخواست‌های مرخصی استفاده شده و قابل حذف نیست."));
       
        await repository.DeleteAsync(leaveType, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}