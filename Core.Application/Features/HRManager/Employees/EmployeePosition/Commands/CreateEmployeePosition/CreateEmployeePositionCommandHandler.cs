using Core.Application.Contracts;
using EmployeePositionEntity = Core.Domain.Entities.Employees.EmployeePosition;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.CreateEmployeePosition;

public class CreateEmployeePositionCommandHandler(
    IEmployeePositionRepository employeePositionRepository,
    IEmployeeRepository employeeRepository,
    IPositionRepository positionRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<CreateEmployeePositionCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateEmployeePositionCommand request, CancellationToken cancellationToken)
    {
        var dto = request.CreateEmployeePositionDTO;

        if (!await employeeRepository.ExistAsync(dto.EmployeeId, cancellationToken))
            return Error.NotFoundById("Employee", dto.EmployeeId);

        if (!await positionRepository.ExistAsync(dto.PositionId, cancellationToken))
            return Error.NotFoundById("Position", dto.PositionId);

        if (await employeePositionRepository.OverlapsAsync(
                dto.EmployeeId, dto.StartDate, dto.EndDate, ct: cancellationToken))
            return Error.Conflict(
                "StartDate", "این کارمند در این بازه‌ی زمانی سمت دیگری دارد.");

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime);

        var employeePosition = mapper.Map<EmployeePositionEntity>(dto);
        employeePosition.Status = employeePosition.CalculateStatus(today);

        await employeePositionRepository.CreateAsync(employeePosition, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(employeePosition.Id);
    }
}