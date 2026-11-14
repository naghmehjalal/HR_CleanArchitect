using Core.Application.Common.Validation;
using static Core.Domain.Common.Constants;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.UpdateLeaveRequest;

public class UpdateLeaveRequestCommandValidator : AbstractValidator<UpdateLeaveRequestCommand>
{
    private static readonly DateOnly MinDate = new(1900, 1, 1);

    public UpdateLeaveRequestCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();

        RuleFor(x => x.UpdateLeaveRequestDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateLeaveRequestDTO.LeaveTypeId).RequiredGuid();

                RuleFor(x => x.UpdateLeaveRequestDTO.StartDate)
                    .GreaterThanOrEqualTo(MinDate)
                    .WithMessage("تاریخ شروع معتبر نیست.");

                RuleFor(x => x.UpdateLeaveRequestDTO.EndDate)
                    .GreaterThanOrEqualTo(x => x.UpdateLeaveRequestDTO.StartDate)
                    .WithMessage("تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد.");

                RuleFor(x => x.UpdateLeaveRequestDTO.Description)
                    .MaximumLength(DescriptionConsts.MaxLength)
                    .WithMessage($"توضیحات نباید بیش از {DescriptionConsts.MaxLength} کاراکتر باشد.");
            });
    }
}