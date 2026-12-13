using Core.Application.DTOs.HR.Employees.EmployeePosition;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionById;

public class GetEmployeePositionByIdQueryHandler(
    IEmployeePositionRepository employeePositionRepository,
    IMapper mapper,
    TimeProvider timeProvider)
    : IRequestHandler<GetEmployeePositionByIdQuery, Result<EmployeePositionDetailsDTO>>
{
    public async Task<Result<EmployeePositionDetailsDTO>> Handle(
        GetEmployeePositionByIdQuery request, CancellationToken cancellationToken)
    {
        var employeePosition = await employeePositionRepository.GetByIdWithDetailsAsync(
            request.Id, cancellationToken);

        if (employeePosition is null)
            Result<EmployeePositionDetailsDTO>.Failure(Error.NotFoundById("EmployeePosition", request.Id));

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime);

        var dto = mapper.Map<EmployeePositionDetailsDTO>(employeePosition);
        dto.Status = employeePosition.CalculateStatus(today);

        return Result<EmployeePositionDetailsDTO>.Success(dto);
    }
}