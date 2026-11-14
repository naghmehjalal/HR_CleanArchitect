using Core.Application.DTOs.HR.Employees.EmployeePosition;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionList;

public class GetEmployeePositionListQuery : IRequest<IReadOnlyList<EmployeePositionListDTO>>;