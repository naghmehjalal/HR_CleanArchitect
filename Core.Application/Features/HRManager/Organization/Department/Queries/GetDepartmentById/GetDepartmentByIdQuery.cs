using Core.Application.DTOs.HR.Organization.Department;
namespace Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentById;
public class GetDepartmentByIdQuery : IRequest<DepartmentDetailsDTO>
{
    public Guid Id { get; set; }
}
