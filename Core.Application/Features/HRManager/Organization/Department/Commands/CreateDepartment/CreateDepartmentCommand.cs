using Core.Application.DTOs.HR.Organization.Department;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;

public class CreateDepartmentCommand :IRequest<BaseCommandResponse>
{
    public CreateDepartmentDTO CreateDepartmentDTO { get; set; } = null!;
}
