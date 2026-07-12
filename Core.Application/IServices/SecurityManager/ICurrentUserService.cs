namespace Core.Application.IServices.SecurityManager;

public interface ICurrentUserService
{
    Guid? UserId { get; }
   //string GetCurrentUser();
}
 