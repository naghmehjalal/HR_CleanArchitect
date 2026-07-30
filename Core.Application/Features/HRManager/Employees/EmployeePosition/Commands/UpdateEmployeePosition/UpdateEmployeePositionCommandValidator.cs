using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.UpdateEmployeePosition;
public class UpdateEmployeePositionCommandValidator : AbstractValidator<UpdateEmployeePositionCommand>
{
    public UpdateEmployeePositionCommandValidator()
    {
        RuleFor(x => x.UpdateEmployeePositionDTO.EmployeeId).RequiredGuid();
        RuleFor(x => x.UpdateEmployeePositionDTO.Id).RequiredGuid();
        RuleFor(x => x.UpdateEmployeePositionDTO.PositionId).RequiredGuid();
        RuleFor(x => x.UpdateEmployeePositionDTO.EndDate)
                .MustBeAfter(x => x.UpdateEmployeePositionDTO.StartDate)
                .When(x => x.UpdateEmployeePositionDTO.EndDate.HasValue);
        RuleFor(x => x.UpdateEmployeePositionDTO.Status).EnumRules();
    }
}
