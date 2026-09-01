using Core.Domain.Common.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.AspNetIdentity;
public class ApplicationUser : IdentityUser<Guid>, IAuditableEntity
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public Gender Gender { get; set; } 
    public bool IsBlocked { get; set; } 
    //------------------------------------------
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? ModifiedAtUtc { get; set; }
    public Guid? ModifiedBy { get; set; }
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public Guid? DeletedBy { get; set; }
    public bool IsDeleted { get; set; }

    public ApplicationUser()
    {
        
    }
    public ApplicationUser(
        string email,
        string userName,
        string? firstName,
        string? lastName)
    {
        Email = email;
        UserName = userName;
        FirstName = firstName;
        LastName = lastName;
    }
}
