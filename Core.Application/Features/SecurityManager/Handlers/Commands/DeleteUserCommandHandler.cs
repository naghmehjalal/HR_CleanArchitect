using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.User;
using Core.Application.Features.SecurityManager.Requests.Commands;
using Core.Application.IServices.SecurityManager;
using MediatR;

namespace Core.Application.Features.SecurityManager.Handlers.Commands;
//public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result<UserDTO>>
//{
//    private readonly ISecurityService _securityService;
//    public DeleteUserCommandHandler(ISecurityService securityService)
//    {
//        _securityService = securityService;
//    }
//    public async Task<Result<UserDTO>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
//    {
//        var Result_userDTO = await _securityService.SoftDeleteUser(request.UserId, cancellationToken);
//        //if (Result_userDTO is null)
//        //    return Result<UserDTO>.Failure("Failed to delete user.");

//        if (Result_userDTO is null)
//        {
//            var message = "Failed to Delete user.";
//            return Result<UserDTO>.Failure(
//                Error.Unexpected("User.DeleteUserCommand", message));
//        }
//        return Result_userDTO;
//    }
//}
