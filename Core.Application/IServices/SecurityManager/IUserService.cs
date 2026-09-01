using Core.Application.DTOs.Identity.User;

namespace Core.Application.IServices.SecurityManager
{
    public interface IUserService
    {
        public Task<Result<UserDTO>> CreateUser(CreateUserDTO createUser, CancellationToken cancellationToken);
        public Task<Result<UserDTO>> UpdateUser(UpdateUserDTO updateUser, CancellationToken cancellationToken);
        public Task<Result<bool>> SoftDeleteUser(Guid userId, CancellationToken cancellationToken);
        public Task<List<UserDTO>> GetActiveUsers();
        public Task<List<UserDTO>> GetAllUsers();
        public Task<bool> EmailExistsAsync(string email);
        public Task<bool> UserNameExistsAsync(string userName);

    }
}
