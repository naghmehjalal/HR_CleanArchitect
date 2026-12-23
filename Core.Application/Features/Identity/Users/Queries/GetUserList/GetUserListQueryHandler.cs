using Core.Application.DTOs.Identity.User;
using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Users.Queries.GetUserList;

public class GetUserListQueryHandler(IUserService userService)
    : IRequestHandler<GetUserListQuery, List<UserDTO>>
{
    public Task<List<UserDTO>> Handle(GetUserListQuery request, CancellationToken ct)
        => request.OnlyActive
            ? userService.GetActiveUsers(ct)
            : userService.GetAllUsers(ct);
}