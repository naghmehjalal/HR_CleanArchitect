using Core.Application.DTOs.Identity.Role;
using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Roles.Commands.UpdateRole;

public class UpdateRoleCommandHandler(IRoleService roleService)
    : IRequestHandler<UpdateRoleCommand, Result<RoleDTO>>
{
    public Task<Result<RoleDTO>> Handle(UpdateRoleCommand request, CancellationToken ct)
        => roleService.UpdateRole(request.UpdateRoleDTO, ct);
}