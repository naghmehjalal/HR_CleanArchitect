using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.UpdateLeaveRequest;

public class UpdateLeaveRequestCommandValidation : AbstractValidator<UpdateLeaveRequestCommand>
{
    public UpdateLeaveRequestCommandValidation()
    {
        RuleFor(x => x.UpdateLeaveRequestDTO).NotEmpty();
        RuleFor(x => x.UpdateLeaveRequestDTO.Id).RequiredGuid();
        RuleFor(x => x.UpdateLeaveRequestDTO.EmployeeId).RequiredGuid();
        RuleFor(x => x.UpdateLeaveRequestDTO.LeaveTypeId).RequiredGuid();
        RuleFor(x => x.UpdateLeaveRequestDTO.StartDate).NotEmpty();
        RuleFor(x => x.UpdateLeaveRequestDTO.EndDate)
              .MustBeAfter(x => x.UpdateLeaveRequestDTO.StartDate);
        RuleFor(x => x.UpdateLeaveRequestDTO.Status).EnumRules();
    }
}
