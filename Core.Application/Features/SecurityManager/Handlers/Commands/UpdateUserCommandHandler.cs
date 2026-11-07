//using Core.Application.Common.Results;
//using Core.Application.DTOs.Identity.User;
//using Core.Application.DTOs.Identity.User.Validators;
//using Core.Application.Features.SecurityManager.Requests.Commands;
//using Core.Application.IServices.SecurityManager;
//using MediatR;

//namespace Core.Application.Features.SecurityManager.Handlers.Commands;

//public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserDTO>>
//{
    
//    private readonly ISecurityService _securityService;
//    public UpdateUserCommandHandler(ISecurityService securityService)
//    {
//        _securityService = securityService;
//    }
//    public async Task<Result<UserDTO>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
//    {
//        var validator = new UpdateUserDTOValidator();
//        var validationResult = await validator.ValidateAsync(request.updateUserDTO);

//        if (validationResult.IsValid == false)
//        {
//           return Result<UserDTO>.Failure(
//                Error.Validation("User.UpdateUserCommand", validationResult));
//        }

//        var Result_userDTO = await _securityService.UpdateUser(request.updateUserDTO, cancellationToken);
       
//        if (Result_userDTO is null)
//        {
//            var message = "Failed to update user.";
//            return Result<UserDTO>.Failure(
//                Error.Unexpected("User.UpdateUserCommand", message));
//        }

//        return Result_userDTO;
//    }
//}
