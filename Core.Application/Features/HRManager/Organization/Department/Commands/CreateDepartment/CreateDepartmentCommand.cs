using Core.Application.DTOs.HR.Organization.Department;
using Core.Application.Responses;
using MediatR;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;

public class CreateDepartmentCommand :IRequest<BaseCommandResponse>
{
    public CreateDepartmentDTO CreateDepartmentDTO { get; set; } = null!;
}
