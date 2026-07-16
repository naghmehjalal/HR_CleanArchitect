using Core.Application.Responses;
using MediatR;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.DeleteDepartment;
public class DeleteDepartmentCommand :IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
