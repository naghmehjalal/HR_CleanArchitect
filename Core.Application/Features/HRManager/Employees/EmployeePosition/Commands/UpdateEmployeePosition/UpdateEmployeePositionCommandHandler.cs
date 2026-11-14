using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.UpdateEmployeePosition;

public class UpdateEmployeePositionCommandHandler(
    IEmployeePositionRepository employeePositionRepository,
    IPositionRepository positionRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<UpdateEmployeePositionCommand, Result>
{
    public async Task<Result> Handle(
        UpdateEmployeePositionCommand request, CancellationToken cancellationToken)
    {
        var employeePosition = await employeePositionRepository.GetByIdAsync(
            request.Id, cancellationToken);
        if (employeePosition is null)
            return Result.Failure(Error.NotFoundById("EmployeePosition", request.Id));

        var dto = request.UpdateEmployeePositionDTO;

        if (dto.PositionId != employeePosition.PositionId &&
            !await positionRepository.ExistAsync(dto.PositionId, cancellationToken))
            return Result.Failure(Error.NotFoundById("Position", dto.PositionId));

        if (await employeePositionRepository.OverlapsAsync(
                employeePosition.EmployeeId, dto.StartDate, dto.EndDate,
                excludeId: employeePosition.Id, ct: cancellationToken))
            return Result.Failure(Error.Conflict(
                "StartDate", "این کارمند در این بازه‌ی زمانی سمت دیگری دارد."));

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime);

        mapper.Map(dto, employeePosition);
        employeePosition.Status = employeePosition.CalculateStatus(today);

        await employeePositionRepository.UpdateAsync(employeePosition, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}