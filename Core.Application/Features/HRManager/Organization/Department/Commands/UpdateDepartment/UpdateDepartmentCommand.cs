using Core.Application.DTOs.HR.Organization.Department;
namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;
public class UpdateDepartmentCommand : IRequest<Result>
{
    public Guid Id { get; set; }
    public UpdateDepartmentDTO UpdateDepartmentDTO { get; set; } = null!;
}
