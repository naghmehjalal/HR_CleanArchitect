using Core.Application.DTOs.HR.Organization.Department;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;

public class CreateDepartmentCommand :IRequest<Result<Guid>>
{
    public CreateDepartmentDTO CreateDepartmentDTO { get; set; } = null!;
}
