namespace Core.Application.DTOs.Identity.Role
{
    public class AssignRolesDTO
    {
        public Guid UserId { get; init; }
        public List<Guid> RoleIds { get; init; } = [];
    }
}
