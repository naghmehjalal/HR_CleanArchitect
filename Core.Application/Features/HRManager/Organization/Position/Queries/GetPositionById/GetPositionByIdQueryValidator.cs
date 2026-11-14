using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionById;

public class GetPositionByIdQueryValidator : AbstractValidator<GetPositionByIdQuery>
{
    public GetPositionByIdQueryValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}