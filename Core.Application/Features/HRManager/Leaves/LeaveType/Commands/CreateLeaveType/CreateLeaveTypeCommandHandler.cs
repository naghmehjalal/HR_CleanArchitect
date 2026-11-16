using Core.Application.Contracts;
using LeaveTypeEntity = Core.Domain.Entities.Leaves.LeaveType;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.CreateLeaveType;

public class CreateLeaveTypeCommandHandler(
    ILeaveTypeRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateLeaveTypeCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        var dto = request.CreateLeaveTypeDTO;
        dto.Name = dto.Name.Trim();

        if (await repository.NameExistsAsync(dto.Name, ct: cancellationToken))
            return Result<Guid>.Failure(
                Error.Conflict("Name", "نوع مرخصی با این نام قبلاً ثبت شده است."));

        var leaveType = mapper.Map<LeaveTypeEntity>(dto);

        await repository.CreateAsync(leaveType, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(leaveType.Id);
    }
}