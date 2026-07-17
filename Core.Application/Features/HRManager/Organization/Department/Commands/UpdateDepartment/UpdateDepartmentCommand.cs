using Core.Application.DTOs.HR.Organization.Department;
namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;
public class UpdateDepartmentCommand : IRequest<BaseCommandResponse>
{
    public UpdateDepartmentDTO UpdateDepartmentDTO { get; set; } = null!;
}
