using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.CreateEmployeePosition;

public class CreateEmployeePositionCommandValidator : AbstractValidator<CreateEmployeePositionCommand>
{
    public CreateEmployeePositionCommandValidator()
    {
        RuleFor(x => x.CreateEmployeePositionDTO.EmployeeId).RequiredGuid();
        RuleFor(x => x.CreateEmployeePositionDTO.PositionId).RequiredGuid();
        RuleFor(x => x.CreateEmployeePositionDTO.EndDate)
                .MustBeAfter(x => x.CreateEmployeePositionDTO.StartDate)
                .When(x => x.CreateEmployeePositionDTO.EndDate.HasValue);
        RuleFor(x => x.CreateEmployeePositionDTO.Status).EnumRules();
    }
}
