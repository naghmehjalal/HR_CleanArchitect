using Core.Application.Common.Validation;
namespace Core.Application.Features.Identity.Users.Commands.DeleteUser;

public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}