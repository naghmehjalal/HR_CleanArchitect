namespace Core.Application.Features.Identity.Users.Commands.DeleteUser;
public class DeleteUserCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}