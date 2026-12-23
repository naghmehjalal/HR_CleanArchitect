using Core.Application.DTOs.Identity.Role;

namespace Core.Application.Features.Identity.UserRoles.Commands.AssignRoles;

public class AssignRolesCommand : IRequest<Result>
{
    public AssignRolesDTO AssignRolesDTO { get; set; } = null!;
}