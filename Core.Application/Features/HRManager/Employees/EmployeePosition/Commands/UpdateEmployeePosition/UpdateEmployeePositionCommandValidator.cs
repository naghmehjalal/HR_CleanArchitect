using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.UpdateEmployeePosition;

public class UpdateEmployeePositionCommandValidator : AbstractValidator<UpdateEmployeePositionCommand>
{
    private static readonly DateOnly MinDate = new(1900, 1, 1);

    public UpdateEmployeePositionCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();

        RuleFor(x => x.UpdateEmployeePositionDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateEmployeePositionDTO.PositionId).RequiredGuid();

                RuleFor(x => x.UpdateEmployeePositionDTO.StartDate)
                    .GreaterThanOrEqualTo(MinDate)
                    .WithMessage("تاریخ شروع معتبر نیست.");

                RuleFor(x => x.UpdateEmployeePositionDTO.EndDate)
                    .Must((command, endDate) => endDate > command.UpdateEmployeePositionDTO.StartDate)
                    .WithMessage("تاریخ پایان باید بعد از تاریخ شروع باشد.")
                    .When(x => x.UpdateEmployeePositionDTO.EndDate.HasValue);
            });
    }
}