using Core.Application.Contracts;
using Core.Domain.Enums;
using LeaveRequestEntity = Core.Domain.Entities.Leaves.LeaveRequest;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CreateLeaveRequest;

public class CreateLeaveRequestCommandHandler(
    ILeaveRequestRepository leaveRequestRepository,
    IEmployeeRepository employeeRepository,
    ILeaveTypeRepository leaveTypeRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateLeaveRequestCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var dto = request.CreateLeaveRequestDTO;

        if (!await employeeRepository.ExistAsync(dto.EmployeeId, cancellationToken))
            return Error.NotFoundById("Employee", dto.EmployeeId);

        if (!await leaveTypeRepository.ExistAsync(dto.LeaveTypeId, cancellationToken))
            return Error.NotFoundById("LeaveType", dto.LeaveTypeId);

        if (await leaveRequestRepository.OverlapsAsync(
                dto.EmployeeId, dto.StartDate, dto.EndDate, ct: cancellationToken))
            return Error.Conflict(
                "StartDate", "این کارمند در این بازه‌ی زمانی مرخصی دیگری دارد.");

        var leaveRequest = mapper.Map<LeaveRequestEntity>(dto);
        leaveRequest.Status = LeaveRequestStatus.Pending;

        await leaveRequestRepository.CreateAsync(leaveRequest, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(leaveRequest.Id);
    }
}