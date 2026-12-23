using Core.Application.DTOs.Identity.Role;

namespace Core.Application.Features.Identity.UserRoles.Queries.GetUserRoles;

public class GetUserRolesQuery : IRequest<Result<List<RoleDTO>>>
{
    public Guid UserId { get; set; }
}