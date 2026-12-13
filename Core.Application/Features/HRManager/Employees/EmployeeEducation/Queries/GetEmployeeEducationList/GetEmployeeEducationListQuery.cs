using Core.Application.DTOs.HR.Employees.EmployeeEducation;

namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Queries.GetEmployeeEducationList;

public class GetEmployeeEducationListQuery :IRequest<Result<IReadOnlyList<EmployeeEducationListDTO>>>
{
}
