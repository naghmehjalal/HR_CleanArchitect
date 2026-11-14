using Core.Application.DTOs.HR.Employees.EmployeePosition;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionsByEmployeeId;
public class GetEmployeePositionsByEmployeeIdQuery
    : IRequest<Result<IReadOnlyList<EmployeePositionListDTO>>>
{
    public Guid EmployeeId { get; set; }
}