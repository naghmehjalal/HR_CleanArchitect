using System.ComponentModel.DataAnnotations;

namespace Core.Application.DTOs.Identity.Role;

public class UpdateRoleDTO
{
    public string Id { get; set; } = default!;

    [Display(Name = "عنوان نقش")]
    [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
    [MaxLength(450, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
    //[Remote(action: "IsRoleNameInUse", controller: "Role", ErrorMessage = "نقش وجود دارد"
    //    , HttpMethod = "Post", AdditionalFields = "__RequestVerificationToken")]
    public required string Name { get; set; }

}
