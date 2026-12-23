using Core.Application.Common.Validation;
namespace Core.Application.Features.Identity.Roles.Queries.GetRoleById;

public class GetRoleByIdQueryValidator : AbstractValidator<GetRoleByIdQuery>
{
    public GetRoleByIdQueryValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}