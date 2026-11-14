using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionById;
public class GetEmployeePositionByIdQueryValidator : AbstractValidator<GetEmployeePositionByIdQuery>
{
    public GetEmployeePositionByIdQueryValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}