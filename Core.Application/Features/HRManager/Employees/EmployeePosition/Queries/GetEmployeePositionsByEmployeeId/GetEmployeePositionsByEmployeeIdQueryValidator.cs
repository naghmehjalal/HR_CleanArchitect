using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionsByEmployeeId;

public class GetEmployeePositionsByEmployeeIdQueryValidator
    : AbstractValidator<GetEmployeePositionsByEmployeeIdQuery>
{
    public GetEmployeePositionsByEmployeeIdQueryValidator()
    {
        RuleFor(x => x.EmployeeId).RequiredGuid();
    }
}