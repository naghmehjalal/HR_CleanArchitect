using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.Users.Queries.GetUserById;

public class GetUserByIdQueryValidator : AbstractValidator<GetUserByIdQuery>
{
    public GetUserByIdQueryValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}