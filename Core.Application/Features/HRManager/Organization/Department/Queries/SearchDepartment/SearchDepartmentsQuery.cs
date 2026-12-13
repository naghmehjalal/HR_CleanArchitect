using Core.Application.DTOs.HR.Organization.Department;
namespace Core.Application.Features.HRManager.Organization.Department.Queries.SearchDepartment;

public class SearchDepartmentsQuery : IRequest<IReadOnlyList<DepartmentListDTO>>
{
    public string? Term { get; set; }
}
