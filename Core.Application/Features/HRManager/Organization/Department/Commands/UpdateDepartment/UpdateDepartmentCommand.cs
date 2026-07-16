using Core.Application.DTOs.HR.Organization.Department;
using Core.Application.Responses;
using MediatR;
namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;
public class UpdateDepartmentCommand : IRequest<BaseCommandResponse>
{
    public UpdateDepartmentDTO UpdateDepartmentDTO { get; set; } = null!;
}
