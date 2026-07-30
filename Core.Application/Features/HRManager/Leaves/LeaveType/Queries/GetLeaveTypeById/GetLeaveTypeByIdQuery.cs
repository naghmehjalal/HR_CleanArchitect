using Core.Application.DTOs.HR.Leaves.LeaveType;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeById
{
    public class GetLeaveTypeByIdQuery : IRequest<LeaveTypeDetailsDTO>
    {
        public Guid Id { get; set; }
    }
}
