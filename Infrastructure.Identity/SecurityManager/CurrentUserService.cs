using Core.Application.IServices.SecurityManager;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Identity.SecurityManager
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? UserId
        {
            get
            {
                //var userId = _httpContextAccessor.HttpContext?
                //    .User?
                //    .FindFirstValue(ClaimTypes.NameIdentifier);

                //return userId is null ? null : Guid.Parse(userId);
                var claim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null)
                    return null;

                return Guid.TryParse(claim.Value, out var id) ? id : null;
            }
        }
    }
}
