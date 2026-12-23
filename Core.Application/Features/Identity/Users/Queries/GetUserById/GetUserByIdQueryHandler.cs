using Core.Application.DTOs.Identity.User;
using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler(IUserService userService)
    : IRequestHandler<GetUserByIdQuery, Result<UserDTO>>
{
    public Task<Result<UserDTO>> Handle(GetUserByIdQuery request, CancellationToken ct)
        => userService.GetUserById(request.Id, ct);
}