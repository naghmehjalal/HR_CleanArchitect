using AutoMapper;
using Core.Application.DTOs.HR.Leaves.LeaveRequest;
using Core.Domain.Entities.Leave_Management;


namespace Core.Application.Profiles
{
    public class LeaveRequestProfile : Profile
    {
        public LeaveRequestProfile()
        {
            CreateMap<LeaveRequest, CreateLeaveRequestDTO>().ReverseMap();
            CreateMap<LeaveRequest, UpdateLeaveRequestDTO>().ReverseMap();
            CreateMap<LeaveRequest, LeaveRequestDetailsDTO>().ReverseMap();
            CreateMap<LeaveRequest, LeaveRequestListDTO>().ReverseMap();
        }
    }
}
