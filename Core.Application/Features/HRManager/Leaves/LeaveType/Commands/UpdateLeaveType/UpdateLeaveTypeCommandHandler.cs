using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.UpdateLeaveType;

public class UpdateLeaveTypeCommandHandler(
    ILeaveTypeRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateLeaveTypeCommand, Result>
{
    public async Task<Result> Handle(
        UpdateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        var leaveType = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (leaveType is null)
            return Result.Failure(Error.NotFoundById("LeaveType", request.Id));

        var dto = request.UpdateLeaveTypeDTO;
        dto.Name = dto.Name.Trim();

        if (await repository.NameExistsAsync(dto.Name, request.Id, cancellationToken))
            return Result.Failure(
                Error.Conflict("Name", "نوع مرخصی با این نام قبلاً ثبت شده است."));

        mapper.Map(dto, leaveType);

        await repository.UpdateAsync(leaveType, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}