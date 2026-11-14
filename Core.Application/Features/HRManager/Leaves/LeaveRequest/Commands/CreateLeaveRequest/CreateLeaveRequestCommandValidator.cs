using Core.Application.Common.Validation;
using static Core.Domain.Common.Constants;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CreateLeaveRequest;

public class CreateLeaveRequestCommandValidator : AbstractValidator<CreateLeaveRequestCommand>
{
    private static readonly DateOnly MinDate = new(1900, 1, 1);

    public CreateLeaveRequestCommandValidator()
    {
        RuleFor(x => x.CreateLeaveRequestDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateLeaveRequestDTO.EmployeeId).RequiredGuid();
                RuleFor(x => x.CreateLeaveRequestDTO.LeaveTypeId).RequiredGuid();

                RuleFor(x => x.CreateLeaveRequestDTO.StartDate)
                    .GreaterThanOrEqualTo(MinDate)
                    .WithMessage("تاریخ شروع معتبر نیست.");

                RuleFor(x => x.CreateLeaveRequestDTO.EndDate)
                    .GreaterThanOrEqualTo(x => x.CreateLeaveRequestDTO.StartDate)
                    .WithMessage("تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد.");

                RuleFor(x => x.CreateLeaveRequestDTO.Description)
                    .MaximumLength(DescriptionConsts.MaxLength)
                    .WithMessage($"توضیحات نباید بیش از {DescriptionConsts.MaxLength} کاراکتر باشد.");
            });
    }
}