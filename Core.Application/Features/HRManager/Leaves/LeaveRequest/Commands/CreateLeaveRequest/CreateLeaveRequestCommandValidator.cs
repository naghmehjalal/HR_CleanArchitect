using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CreateLeaveRequest;
public class CreateLeaveRequestCommandValidator : AbstractValidator<CreateLeaveRequestCommand>
{
    public CreateLeaveRequestCommandValidator()
    {
        RuleFor(x => x.CreateLeaveRequestDTO).NotEmpty();
        RuleFor(x => x.CreateLeaveRequestDTO.EmployeeId).RequiredGuid();
        RuleFor(x => x.CreateLeaveRequestDTO.LeaveTypeId).RequiredGuid();
        RuleFor(x => x.CreateLeaveRequestDTO.StartDate).NotEmpty();
        RuleFor(x => x.CreateLeaveRequestDTO.EndDate)
              .MustBeAfter(x => x.CreateLeaveRequestDTO.StartDate);
        RuleFor(x => x.CreateLeaveRequestDTO.Status).EnumRules();

    }
}
