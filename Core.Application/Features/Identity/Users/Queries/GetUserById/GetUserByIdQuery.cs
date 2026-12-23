using Core.Application.DTOs.Identity.User;

namespace Core.Application.Features.Identity.Users.Queries.GetUserById;

public class GetUserByIdQuery : IRequest<Result<UserDTO>>
{
    public Guid Id { get; set; }
}
