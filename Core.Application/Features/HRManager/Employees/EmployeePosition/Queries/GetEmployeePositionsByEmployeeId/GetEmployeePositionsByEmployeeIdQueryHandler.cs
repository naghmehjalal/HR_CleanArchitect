using Core.Application.DTOs.HR.Employees.EmployeePosition;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionsByEmployeeId;

public class GetEmployeePositionsByEmployeeIdQueryHandler(
    IEmployeePositionRepository employeePositionRepository,
    IEmployeeRepository employeeRepository,
    IMapper mapper,
    TimeProvider timeProvider)
    : IRequestHandler<GetEmployeePositionsByEmployeeIdQuery,
        Result<IReadOnlyList<EmployeePositionListDTO>>>
{
    public async Task<Result<IReadOnlyList<EmployeePositionListDTO>>> Handle(
        GetEmployeePositionsByEmployeeIdQuery request, CancellationToken cancellationToken)
    {
        if (!await employeeRepository.ExistAsync(request.EmployeeId, cancellationToken))
            return Error.NotFoundById("Employee", request.EmployeeId);

        var items = await employeePositionRepository.GetByEmployeeIdWithDetailsAsync(
            request.EmployeeId, cancellationToken);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime);

        var dtos = mapper.Map<List<EmployeePositionListDTO>>(items);
        for (var i = 0; i < dtos.Count; i++)
            dtos[i].Status = items[i].CalculateStatus(today);

        return dtos;
    }
}