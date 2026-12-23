using Core.Application.DTOs.Identity.Role;
namespace Core.Application.Features.Identity.Roles.Queries.GetRoleById;
public class GetRoleByIdQuery : IRequest<Result<RoleDTO>>
{
    public Guid Id { get; set; }
}