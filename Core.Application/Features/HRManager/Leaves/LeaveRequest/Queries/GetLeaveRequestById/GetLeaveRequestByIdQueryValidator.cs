using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestById;

public class GetLeaveRequestByIdQueryValidator : AbstractValidator<GetLeaveRequestByIdQuery>
{
    public GetLeaveRequestByIdQueryValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}