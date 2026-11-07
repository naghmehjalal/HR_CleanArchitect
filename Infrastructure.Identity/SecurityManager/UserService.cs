//using Core.Application.Common.Results;
//using Core.Application.DTOs.Identity.User;
//using Core.Application.IServices.SecurityManager;
//using Infrastructure.Identity.AspNetIdentity;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;

//namespace Infrastructure.Identity.SecurityManager
//{
//    public class UserService(UserManager<ApplicationUser> userManager) : IUserService
//    {
//        private readonly UserManager<ApplicationUser> _userManager = userManager;
//        public async Task<Result<UserDTO>> CreateUser(CreateUserDTO createUser, CancellationToken cancellationToken)
//        {
//            try
//            {
//                cancellationToken.ThrowIfCancellationRequested();
//                var newUser = new ApplicationUser(createUser.Email,createUser.UserName,
//                                                    createUser.FirstName,createUser.LastName);
//                var result = await _userManager.CreateAsync(newUser, createUser.Password);
//                if (!result.Succeeded)
//                {
//                    var message = string.Join(", ", result.Errors.Select(e => e.Description));
//                    return Result<UserDTO>.Failure(Error.Unexpected("User.CreateUser", message));
//                }

//                var userDto = new UserDTO
//                {
//                    UserId = newUser.Id,
//                    Email = newUser.Email!,
//                    FirstName = newUser.FirstName,
//                    LastName = newUser.LastName,
//                    EmailConfirmed = newUser.EmailConfirmed,
//                    IsBlocked = newUser.IsBlocked,
//                    IsDeleted = newUser.IsDeleted,
//                };
//                return Result<UserDTO>.Success(userDto);
//            }
//            catch (OperationCanceledException)
//            {
//                var message = "Operation was canceled.";
//                return Result<UserDTO>.Failure(Error.Cancel("User.CreateUser", message));
//            }
//            catch (Exception)
//            {
//                return Result<UserDTO>.Failure(Error.Unexpected("User.CreateUser", "An unexpected error occurred."));
//            }
//        }
//        public async Task<Result<UserDTO>> UpdateUser(UpdateUserDTO updateUser, CancellationToken cancellationToken)
//        {
//            try
//            {
//                cancellationToken.ThrowIfCancellationRequested();

//                var user = await _userManager.FindByIdAsync(updateUser.Id.ToString());
//                if (user == null)
//                    return Result<UserDTO>.Failure(Error.NotFound("User.UpdateUser", $"User with id '{updateUser.Id}' was not found."));

//                user.FirstName = updateUser.FirstName;
//                user.LastName = updateUser.LastName;
//                user.Gender = updateUser.Gender;
//                var result = await _userManager.UpdateAsync(user);

//                if (!result.Succeeded)
//                {
//                    var message = string.Join(", ", result.Errors.Select(e => e.Description));
//                    return Result<UserDTO>.Failure(Error.Unexpected("User.UpdateUser", message));
//                }

//                var userDto = new UserDTO
//                {
//                    UserId = user.Id,
//                    Email = user.Email!,
//                    FirstName = user.FirstName,
//                    LastName = user.LastName,
//                    EmailConfirmed = user.EmailConfirmed,
//                    IsBlocked = user.IsBlocked,
//                    IsDeleted = user.IsDeleted,
//                };
//                return Result<UserDTO>.Success(userDto);
//            }
//            catch (OperationCanceledException)
//            {
//                var message = "Operation was canceled.";
//                return Result<UserDTO>.Failure(Error.Cancel("User.UpdateUser", message));
//            }
//            catch (Exception)
//            {
//               return Result<UserDTO>.Failure( Error.Unexpected("User.UpdateUser", "Unexpected error"));
//            }
//        }
//        public async Task<Result<bool>> SoftDeleteUser(Guid userId, CancellationToken cancellationToken)
//        {
//            try
//            {
//                cancellationToken.ThrowIfCancellationRequested();

//                var user = await _userManager.FindByIdAsync(userId.ToString());
//                if (user is null)
//                    return Result<bool>.Failure(Error.NotFound("User.SoftDeleteUser", $"User with id '{userId}' was not found."));

//                user.IsDeleted = true;
//                var result = await _userManager.UpdateAsync(user);

//                if (!result.Succeeded)
//                {
//                    var message = string.Join(", ", result.Errors.Select(e => e.Description));
//                    return Result<bool>.Failure(Error.Unexpected("User.SoftDeleteUser", message));
//                }
//                return Result<bool>.Success(true);
//            }
//            catch (OperationCanceledException)
//            {
//                var message = "Operation was canceled.";
//                return Result<bool>.Failure(Error.Cancel("User.SoftDeleteUser", message));
//            }
//            catch (Exception)
//            {
//                return Result<bool>.Failure(Error.Unexpected("User.SoftDeleteUser", "Unexpected error"));
//            }
//        }
//        public async Task<List<UserDTO>> GetActiveUsers()
//        {
//            var list = await _userManager.Users
//                .Where(u => !u.IsDeleted )
//                .Select  (u => new UserDTO{
//                    UserId = u.Id,
//                    UserName = u.UserName!,
//                    Email = u.Email!,
//                    FirstName = u.FirstName,
//                    LastName = u.LastName,
//                    Gender = u.Gender,
//                    EmailConfirmed = u.EmailConfirmed,
//                    IsBlocked = u.IsBlocked,
//                    IsDeleted = u.IsDeleted
//                }).ToListAsync();

//            return list;
//        }
//        public async Task<List<UserDTO>> GetAllUsers()
//        {
//            var list = await _userManager.Users
//                .Select(u => new UserDTO
//                {
//                    UserId = u.Id,
//                    UserName = u.UserName!,
//                    Email = u.Email!,
//                    FirstName = u.FirstName,
//                    LastName = u.LastName,
//                    Gender = u.Gender,
//                    EmailConfirmed = u.EmailConfirmed,
//                    IsBlocked = u.IsBlocked,
//                    IsDeleted = u.IsDeleted
//                }).ToListAsync();

//            return list;
//        }
//        public async Task<bool> UserNameExistsAsync(string userName)
//        {
//            var user = await _userManager.FindByNameAsync(userName);
//            if (user != null)
//                return true;
//            return false;
//        }
//        public async Task<bool> EmailExistsAsync(string email)
//        {
//            var user = await _userManager.FindByEmailAsync(email);
//            if (user != null)
//                return true;
//            return false;
//        }

//    }
//}
