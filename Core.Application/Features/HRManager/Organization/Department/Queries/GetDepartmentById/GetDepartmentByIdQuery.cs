using Core.Application.DTOs.HR.Organization.Department;
namespace Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentById;
public class GetDepartmentByIdQuery : IRequest<Result<DepartmentDetailsDTO>>
{
    public Guid Id { get; set; }
}