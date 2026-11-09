using System.Security.Claims;
using Core.Application.IServices.SecurityManager;
using Microsoft.AspNetCore.Http;
namespace Infrastructure.Identity.SecurityManager;
public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid? UserId
    {
        get
        {
            var value = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }
}