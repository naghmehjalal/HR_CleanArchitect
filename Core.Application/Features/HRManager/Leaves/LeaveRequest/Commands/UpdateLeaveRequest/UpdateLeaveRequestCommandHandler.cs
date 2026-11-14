using Core.Application.Contracts;
using Core.Domain.Enums;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.UpdateLeaveRequest;

public class UpdateLeaveRequestCommandHandler(
    ILeaveRequestRepository leaveRequestRepository,
    ILeaveTypeRepository leaveTypeRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateLeaveRequestCommand, Result>
{
    public async Task<Result> Handle(
        UpdateLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await leaveRequestRepository.GetByIdAsync(
            request.Id, cancellationToken);
        if (leaveRequest is null)
            return Result.Failure(Error.NotFoundById("LeaveRequest", request.Id));

        if (leaveRequest.Status != LeaveRequestStatus.Pending)
            return Result.Failure(Error.Conflict(
                "Status", "فقط درخواست مرخصی در وضعیت «در انتظار» قابل ویرایش است."));

        var dto = request.UpdateLeaveRequestDTO;

        if (dto.LeaveTypeId != leaveRequest.LeaveTypeId &&
            !await leaveTypeRepository.ExistAsync(dto.LeaveTypeId, cancellationToken))
            return Result.Failure(Error.NotFoundById("LeaveType", dto.LeaveTypeId));

        if (await leaveRequestRepository.OverlapsAsync(
                leaveRequest.EmployeeId, dto.StartDate, dto.EndDate,
                excludeId: leaveRequest.Id, ct: cancellationToken))
            return Result.Failure(Error.Conflict(
                "StartDate", "این کارمند در این بازه‌ی زمانی مرخصی دیگری دارد."));

        mapper.Map(dto, leaveRequest);

        await leaveRequestRepository.UpdateAsync(leaveRequest, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}