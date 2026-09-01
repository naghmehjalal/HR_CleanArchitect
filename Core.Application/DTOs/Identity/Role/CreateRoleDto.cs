namespace Core.Application.DTOs.Identity.Role;
public class CreateRoleDTO
{
    //[Remote(action: "IsRoleNameInUse", controller: "Role", ErrorMessage = "نقش وجود دارد"
    //    , HttpMethod = "Post", AdditionalFields = "__RequestVerificationToken")]
    public required string Name { get; set; }
}
