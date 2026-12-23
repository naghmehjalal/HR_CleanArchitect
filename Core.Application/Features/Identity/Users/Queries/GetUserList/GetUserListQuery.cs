using Core.Application.DTOs.Identity.User;
namespace Core.Application.Features.Identity.Users.Queries.GetUserList;

public class GetUserListQuery : IRequest<List<UserDTO>>
{
    public bool OnlyActive { get; set; }
}
