using Core.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.AspNetIdentity;

public class ApplicationRole : IdentityRole<Guid>, IAuditableEntity
{
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    //-----------------------------------
    public DateTimeOffset? ModifiedAtUtc { get; set; }
    public Guid? ModifiedBy { get; set; } = Guid.Empty;
    //-----------------------------------
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public Guid? DeletedBy { get; set; } = Guid.Empty;
    public bool IsDeleted { get; set; }
}
