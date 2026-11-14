using Core.Application.DTOs.HR.Employees.EmployeePosition;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionList;

public class GetEmployeePositionListQueryHandler(
    IEmployeePositionRepository employeePositionRepository,
    IMapper mapper,
    TimeProvider timeProvider)
    : IRequestHandler<GetEmployeePositionListQuery, IReadOnlyList<EmployeePositionListDTO>>
{
    public async Task<IReadOnlyList<EmployeePositionListDTO>> Handle(
        GetEmployeePositionListQuery request, CancellationToken cancellationToken)
    {
        var items = await employeePositionRepository.GetAllWithDetailsAsync(cancellationToken);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime);

        var dtos = mapper.Map<List<EmployeePositionListDTO>>(items);
        for (var i = 0; i < dtos.Count; i++)
            dtos[i].Status = items[i].CalculateStatus(today);

        return dtos;
    }
}