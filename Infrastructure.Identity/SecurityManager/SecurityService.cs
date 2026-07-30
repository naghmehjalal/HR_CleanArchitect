using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.Role;
using Core.Application.DTOs.Identity.User;
using Core.Application.IServices.EmailManager;
using Core.Application.IServices.SecurityManager;
using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Encodings.Web;

namespace Infrastructure.Identity.SecurityManager;

public class SecurityService(UserManager<ApplicationUser> userManager,
               RoleManager<ApplicationRole> roleManager,
               SignInManager<ApplicationUser> signInManager,
               SecurityContext appDbContex,
               IEmailService emailService,
               IHttpContextAccessor httpContextAccessor) : ISecurityService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly SecurityContext _appDbContext = appDbContex;
    private readonly IEmailService _emailService = emailService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<Result<bool>> SoftDeleteUser(string userId, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Result<bool>.Failure(
                   Error.NotFound("User.SoftDeleteUser", $"User with id '{userId}' was not found."));
            }

            // Pass the cancellationToken to async methods if possible
            user.IsDeleted = true;
            var result = await _userManager.UpdateAsync(user);
            cancellationToken.ThrowIfCancellationRequested();

            if (!result.Succeeded)
            {
                var message = string.Join(", ",
                result.Errors.Select(e => e.Description));

                return Result<bool>.Failure(
                    Error.Unexpected("User.SoftDeleteUser", message));
            }
            return Result<bool>.Success(true);
        }
        catch (OperationCanceledException)
        {
            var message = "Operation was canceled.";
            return Result<bool>.Failure(
                Error.Cancel("User.SoftDeleteUser", message));
        }
        catch (Exception ex)
        {
            // Optional: log the exception
            var message = $"Unexpected error: {ex.Message}";
            return Result<bool>.Failure(
                 Error.Unexpected("User.SoftDeleteUser", message));
        }
    }
    public async Task<Result<UserDTO>> CreateUser(CreateUserDTO createUser, CancellationToken cancellationToken)
    {
        try
        {
            // var newUser = _mapper.Map<ApplicationUser>(createUser);
            var newUser = new ApplicationUser(
            createUser.Email,
            createUser.UserName,
            createUser.FirstName,
            createUser.LastName
        );
            newUser.IsBlocked = createUser.IsBlocked;
            newUser.IsDeleted = createUser.IsDeleted;
            newUser.CreatedBy = createUser.CreatedBy;
            // Pass the cancellationToken to async methods if possible
            var result = await _userManager.CreateAsync(newUser, createUser.Password);
            cancellationToken.ThrowIfCancellationRequested();

            if (!result.Succeeded)
            {
                var message = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserDTO>.Failure(
                    Error.Unexpected("User.CreateUser", message));
            }

            var userDto = new UserDTO
            {
                UserId = newUser.Id,
                Email = newUser.Email,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                EmailConfirmed = newUser.EmailConfirmed,
                IsBlocked = newUser.IsBlocked,
                IsDeleted = newUser.IsDeleted,
            };

            return Result<UserDTO>.Success(userDto);
        }
        catch (OperationCanceledException)
        {
            var message = "Operation was canceled.";
            return Result<UserDTO>.Failure(
                Error.Cancel("User.CreateUser", message));
        }
        catch (Exception ex)
        {
            var message = $"Unexpected error: {ex.Message}";
            return Result<UserDTO>.Failure(
                 Error.Unexpected("User.CreateUser", message));
        }
    }
    public async Task<Result<UserDTO>> UpdateUser(UpdateUserDTO updateUser, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(updateUser.UserId.ToString());
            if (user == null)
            {
                return Result<UserDTO>.Failure(
                       Error.NotFound("User.SoftDeleteUser", $"User with id '{updateUser.UserId}' was not found."));
            }

            // Pass the cancellationToken to async methods if possible
            user.FirstName = updateUser.FirstName;
            user.LastName = updateUser.LastName;
            user.Email = updateUser.Email;
            user.EmailConfirmed = updateUser.EmailConfirmed;
            user.IsBlocked = updateUser.IsBlocked;
            user.IsDeleted = updateUser.IsDeleted;
            user.ModifiedBy = updateUser.ModifiedBy;

            var result = await _userManager.UpdateAsync(user);

            cancellationToken.ThrowIfCancellationRequested();

            if (!result.Succeeded)
            {
                var message = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserDTO>.Failure(
                    Error.Unexpected("User.UpdateUser", message));
            }

            var userDto = new UserDTO
            {
                UserId = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailConfirmed = user.EmailConfirmed,
                IsBlocked = user.IsBlocked,
                IsDeleted = user.IsDeleted,
            };
            return Result<UserDTO>.Success(userDto);
        }
        catch (OperationCanceledException)
        {
            var message = "Operation was canceled.";
            return Result<UserDTO>.Failure(
                Error.Cancel("User.UpdateUser", message));
        }
        catch (Exception ex)
        {
            // Optional: log the exception
            var message = $"Unexpected error: {ex.Message}";
            return Result<UserDTO>.Failure(
                 Error.Unexpected("User.UpdateUser", message));
        }
    }
    public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO register, CancellationToken cancellationToken)
    {
        try
        {
            var newUser = new ApplicationUser();

            newUser.Email = register.Email;
            newUser.UserName = register.UserName;
            newUser.IsBlocked = false;
            newUser.IsDeleted = false;

            // Pass the cancellationToken to async methods if possible
            var result = await _userManager.CreateAsync(newUser, register.Password);
            cancellationToken.ThrowIfCancellationRequested();

            if (!result.Succeeded)
            {
                var message = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserDTO>.Failure(
                    Error.Unexpected("User.RegisterUser", message));
            }

            var code = await _userManager.GenerateEmailConfirmationTokenAsync(newUser);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));


            var request = _httpContextAccessor?.HttpContext?.Request;
            var callbackUrl = $"{request?.Scheme}://{request?.Host}/Accounts/EmailConfirm?email={newUser.Email}&code={code}";
            var encodeCallbackUrl = $"{HtmlEncoder.Default.Encode(callbackUrl)}";

            var emailSubject = $"Confirm your email";
            var emailMessage = $"Please confirm your account by <a href='{encodeCallbackUrl}'>clicking here</a>.";

            await _emailService.SendEmailAsync(newUser.Email ?? "", emailSubject, emailMessage);

            var userDto = new UserDTO()
            {
                UserId=newUser.Id,
                Email = register.Email,
                UserName = register.UserName,
                IsBlocked = false,
                IsDeleted = false,
            };
            return Result<UserDTO>.Success(userDto);
        }
        catch (OperationCanceledException)
        {
            var message = "Operation was canceled.";
            return Result<UserDTO>.Failure(
                Error.Cancel("User.RegisterUser", message));
        }
        catch (Exception ex)
        {
            // Optional: log the exception
            var message = $"Unexpected error: {ex.Message}";
            return Result<UserDTO>.Failure(
                 Error.Unexpected("User.RegisterUser", message));
        }
    }

    //public async Task<List<UserDTO>> GetExistUsers()
    //{
    //    var users = await _userManager.Users
    //                         .Where(u => !u.IsDeleted)
    //                         .ToListAsync();

    //    //var users = await _userManager.Users
    //    //    .Where(u => !u.IsDelete || u.IsDelete == null)
    //    //    .Select(u => new
    //    //    {
    //    //        u.Id,
    //    //        u.Email,
    //    //        u.UserName,
    //    //        LoginType = _appDbContext.UserLogins
    //    //            .Where(l => l.UserId == u.Id)
    //    //            .Select(l => l.LoginProvider)
    //    //            .FirstOrDefault() ?? "Local"
    //    //    })
    //    //    .ToListAsync();

    //    //        var users = await _userManager.Users
    //    //.Where(u => !u.IsDelete || u.IsDelete == null)
    //    //.Select(u => new
    //    //{
    //    //    u.Id,
    //    //    u.Email,
    //    //    u.UserName,
    //    //    LoginType = _appDbContext.UserLogins
    //    //        .Where(l => l.UserId == u.Id)
    //    //        .Select(l => l.LoginProvider)
    //    //        .FirstOrDefault() ?? "Local"
    //    //})
    //    //.ToListAsync();
    //    return _mapper.Map<List<UserDTO>>(users);
    //}
    //public async Task<List<UserDTO>> GetAllUsers()
    //{
    //    var users = await _userManager.Users
    //                          .ToListAsync();

    //    return _mapper.Map<List<UserDTO>>(users);
    //}
    //public async Task<List<UserDTO>> GetUsersOfRole(string roleName)
    //{

    //    var users = await _userManager.GetUsersInRoleAsync(roleName);

    //    return _mapper.Map<List<UserDTO>>(users);
    //}

    //public async Task<UserDTO> CreateUser(CreateUserDTO createUser)
    //{
    //    var newUser = _mapper.Map<ApplicationUser>(createUser);
    //    var result = await _userManager.CreateAsync(newUser, createUser.Password);
    //    if (!result.Succeeded)
    //    {
    //        throw new ValidationException(
    //            result.Errors.Select(e => e.Description)
    //        );
    //    }
    //    return _mapper.Map<UserDTO>(newUser);
    //}



    //public async Task<UserDTO> UpdateUser(UpdateUserDTO updateUser)
    //{
    //    var user = await _userManager.FindByIdAsync(updateUser.UserId);
    //    if (user == null)
    //        throw new NotFoundException($"User with id '{updateUser.UserId}' was not found.");

    //    _mapper.Map(updateUser, user);
    //    var result = await _userManager.UpdateAsync(user);
    //    if (!result.Succeeded)
    //    {
    //        throw new ValidationException(
    //            result.Errors.Select(e => e.Description)
    //        );
    //    }
    //    return _mapper.Map<UserDTO>(user);
    //}

    public async Task<bool> IsEmailExisting(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user != null)
            return true;
        return false;

    }

    public async Task<bool> IsUserNameExisting(string userName)
    {
        var user = await _userManager.FindByNameAsync(userName);
        if (user != null)
            return true;
        return false;

    }

    public async Task<bool> IsRoleNameExisting(string roleName)
    {

        var role = await _roleManager.FindByNameAsync(roleName);
        if (role != null)
            return true;
        return false;

    }
    //--------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------
    #region Role
    public async Task<List<ApplicationRole>> GetRoles()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        return roles;
    }

    public async Task<ApplicationRole> GetRole(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        return role == null ? throw new ArgumentNullException(nameof(id)) : role;
    }

    //public async Task<IdentityResult> CreateRole(CreateRoleDto CreateRole)
    //{
    //    var role = new IdentityRole(CreateRole.Name);
    //    var result = await _roleManager.CreateAsync(role);
    //    return result;
    //}

    public async Task<IdentityResult> UpdateRole(UpdateRoleDTO editRole)
    {
        var role = await _roleManager.FindByIdAsync(editRole.Id);
        if (role != null)
        {
            role.Name = editRole.Name;
            role.NormalizedName = editRole.Name.ToUpperInvariant();

            var result = await _roleManager.UpdateAsync(role);
            return result;
            // return await _roleManager.UpdateAsync(rol);
        }
        return new IdentityResult { Errors = { } };
    }

    //public async Task<IdentityResult> UpdateRole(Role_DTO editRole)
    //{
    //    // 1️⃣ بررسی وجود نقش
    //    var role = await _roleManager.FindByIdAsync(editRole.Id);
    //    if (role == null)
    //        return IdentityResult.Failed(new IdentityError
    //        {
    //            Code = "RoleNotFound",
    //            Description = "The specified role does not exist."
    //        });

    //    // 2️⃣ بررسی تکراری نبودن نام نقش
    //    var existingRole = await _roleManager.FindByNameAsync(editRole.Name);
    //    if (existingRole != null && existingRole.Id != editRole.Id)
    //        return IdentityResult.Failed(new IdentityError
    //        {
    //            Code = "DuplicateRoleName",
    //            Description = $"A role with the name '{editRole.Name}' already exists."
    //        });

    //    // 3️⃣ مقداردهی فیلدها
    //    role.Name = editRole.Name;
    //    role.NormalizedName = editRole.Name.ToUpperInvariant();

    //    try
    //    {
    //        // 4️⃣ تلاش برای بروزرسانی
    //        var result = await _roleManager.UpdateAsync(role);

    //        // 5️⃣ بررسی نتیجه
    //        if (!result.Succeeded)
    //        {
    //            // بررسی خطای همزمانی
    //            var concurrencyError = result.Errors.FirstOrDefault(e =>
    //                e.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure));

    //            if (concurrencyError != null)
    //            {
    //                return IdentityResult.Failed(new IdentityError
    //                {
    //                    Code = "ConcurrencyConflict",
    //                    Description = "The role was modified or deleted by another process. Please reload and try again."
    //                });
    //            }

    //            // سایر خطاها را برگردان
    //            return result;
    //        }

    //        return result; // موفقیت‌آمیز
    //    }
    //    catch (Exception ex)
    //    {
    //        // 6️⃣ مدیریت خطای غیرمنتظره
    //        return IdentityResult.Failed(new IdentityError
    //        {
    //            Code = "Exception",
    //            Description = $"Unexpected error occurred while updating the role: {ex.Message}"
    //        });
    //    }
    //}


    public async Task<IdentityResult> DeleteRole(string id)
    {
        if (string.IsNullOrEmpty(id))
            return new IdentityResult { Errors = { } };

        var role = await _roleManager.FindByIdAsync(id);

        if (role == null)
            return new IdentityResult { Errors = { } };

        return await _roleManager.DeleteAsync(role);

    }

    //public async Task<List<RoleSelectionDTO>> GetRolesWithSelectionForUserAsync(string userId)
    //{

    //    var allRoles = _roleManager.Roles.ToList();
    //    var roleList = new List<RoleSelectionDTO>();

    //    if (allRoles.Count == 0)
    //        return roleList;

    //    if (userId != "0")
    //    {
    //        var user = await _userManager.FindByIdAsync(userId);
    //        if (user == null)
    //            throw new ArgumentNullException(nameof(userId));

    //        var userRoles = await _userManager.GetRolesAsync(user);
    //        if (userRoles.Count != 0)
    //        {
    //            roleList = allRoles.Select(role => new RoleSelectionDTO
    //            {
    //                RoleName = role.Name,
    //                IsSelected = userRoles.Contains(role.Name)
    //            }).ToList();
    //            return roleList;
    //        }
    //    }

    //    roleList = allRoles.Select(role => new RoleSelectionDTO
    //    {
    //        RoleName = role.Name,
    //        IsSelected = false
    //    }).ToList();

    //    return roleList;
    //}

    public async Task<RoleSelectionOfUserDTO> GetRolesWithSelectionForUserAsync(string userId)
    {
        var assignRole = new RoleSelectionOfUserDTO();
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            throw new ArgumentNullException(nameof(userId));

        //------------------------------------------

        assignRole.UserId = user.Id;
        assignRole.UserName = user.UserName;

        var allRoles = _roleManager.Roles.ToList();
        var roleList = new List<RoleSelectionDTO>();


        //------------------------------------------
        if (allRoles.Count == 0)
            return assignRole;
        //-------------------------------------------

        var userRoles = await _userManager.GetRolesAsync(user);
        if (userRoles.Count != 0)
        {
            roleList = allRoles.Select(role => new RoleSelectionDTO
            {
                RoleName = role.Name,
                IsSelected = userRoles.Contains(role.Name)
            }).ToList();
        }
        else
        {
            roleList = allRoles.Select(role => new RoleSelectionDTO
            {
                RoleName = role.Name,
                IsSelected = false
            }).ToList();
        }
        assignRole.roleSelections = roleList;

        return assignRole;
    }

    public Task<List<UserDTO>> GetExistUsers()
    {
        throw new NotImplementedException();
    }

    public Task<List<UserDTO>> GetAllUsers()
    {
        throw new NotImplementedException();
    }

    public Task<List<UserDTO>> GetUsersOfRole(string roleName)
    {
        throw new NotImplementedException();
    }

    #endregion
}
