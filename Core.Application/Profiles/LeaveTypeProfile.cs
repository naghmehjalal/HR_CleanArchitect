using AutoMapper;
using Core.Application.DTOs.HR.Leaves.LeaveType;
using Core.Domain.Entities.Leaves;

namespace Core.Application.Profiles
{
    public class LeaveTypeProfile :Profile
    {
        public LeaveTypeProfile()
        {
            CreateMap<LeaveType,CreateLeaveTypeDTO>().ReverseMap();
            CreateMap<LeaveType, UpdateLeaveTypeDTO>().ReverseMap();
            CreateMap<LeaveType, LeaveTypeDetailsDTO>().ReverseMap();
            CreateMap<LeaveType, LeaveTypeListDTO>().ReverseMap();
        }
    }
}
