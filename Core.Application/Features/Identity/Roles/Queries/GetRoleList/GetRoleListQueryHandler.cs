using Core.Application.DTOs.Identity.Role;
using Core.Application.IServices.SecurityManager;
namespace Core.Application.Features.Identity.Roles.Queries.GetRoleList;

public class GetRoleListQueryHandler(IRoleService roleService)
    : IRequestHandler<GetRoleListQuery, List<RoleDTO>>
{
    public Task<List<RoleDTO>> Handle(GetRoleListQuery request, CancellationToken ct)
        => roleService.GetRoles(ct);
}