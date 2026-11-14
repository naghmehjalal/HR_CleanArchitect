using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.CreateEmployeePosition;
public class CreateEmployeePositionCommandValidator : AbstractValidator<CreateEmployeePositionCommand>
{
    private static readonly DateOnly MinDate = new(1900, 1, 1);
    public CreateEmployeePositionCommandValidator()
    {
        RuleFor(x => x.CreateEmployeePositionDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateEmployeePositionDTO.EmployeeId).RequiredGuid();
                RuleFor(x => x.CreateEmployeePositionDTO.PositionId).RequiredGuid();

                RuleFor(x => x.CreateEmployeePositionDTO.StartDate)
                    .GreaterThanOrEqualTo(MinDate)
                    .WithMessage("تاریخ شروع معتبر نیست.");

                RuleFor(x => x.CreateEmployeePositionDTO.EndDate)
                    .Must((command, endDate) => endDate > command.CreateEmployeePositionDTO.StartDate)
                    .WithMessage("تاریخ پایان باید بعد از تاریخ شروع باشد.")
                    .When(x => x.CreateEmployeePositionDTO.EndDate.HasValue);
            });
    }
}