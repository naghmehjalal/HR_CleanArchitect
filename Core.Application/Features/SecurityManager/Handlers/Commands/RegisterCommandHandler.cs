//using Core.Application.Common.Results;
//using Core.Application.DTOs.Identity.User;
//using Core.Application.DTOs.Identity.User.Validators;
//using Core.Application.Features.SecurityManager.Requests.Commands;
//using Core.Application.IServices.SecurityManager;
//using FluentValidation;
//using MediatR;
//using System.ComponentModel.DataAnnotations;

//namespace Core.Application.Features.SecurityManager.Handlers.Commands;
//public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterDTO>>
//{
//    private readonly ISecurityService _securityService;
//    public RegisterCommandHandler(ISecurityService securityService)
//    {
//        _securityService = securityService;
//    }
//    public async Task<Result<RegisterDTO>> Handle(RegisterCommand request, CancellationToken cancellationToken)
//    {
//        var validator= new RegisterValidator();
//        var validationResult = await validator.ValidateAsync(request.registerDTO);
//        if (validationResult.IsValid)
//        {
//            return Result<RegisterDTO>.Failure(
//     Error.Validation("User.RegisterCommand", validationResult));
//        }

//        var Result_userDTO = await _securityService.CreateUser(request.registerDTO, cancellationToken);

//        if (Result_userDTO is null)
//        {
//            var message = "Failed to Create user.";
//            return Result<UserDTO>.Failure(
//                Error.Unexpected("User.CreateUserCommand", message));
//        }
//        return Result_userDTO;
//    }
//}
