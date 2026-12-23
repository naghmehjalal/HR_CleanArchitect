using Core.Application.DTOs.Identity.User;
namespace Core.Application.IServices.SecurityManager;

public interface IUserService
{
    Task<Result<UserDTO>> CreateUser(CreateUserDTO createUser, CancellationToken cancellationToken);
    Task<Result<UserDTO>> UpdateUser(UpdateUserDTO updateUser, CancellationToken cancellationToken);
    Task<Result> SoftDeleteUser(Guid userId, CancellationToken cancellationToken);
    Task<List<UserDTO>> GetActiveUsers(CancellationToken cancellationToken = default);
    Task<List<UserDTO>> GetAllUsers(CancellationToken cancellationToken = default);
    Task<bool> EmailExists(string email, CancellationToken cancellationToken = default);
    Task<bool> UserNameExists(string userName, CancellationToken cancellationToken = default);

    Task<Result<UserDTO>> GetUserById(Guid userId, CancellationToken cancellationToken = default);
}