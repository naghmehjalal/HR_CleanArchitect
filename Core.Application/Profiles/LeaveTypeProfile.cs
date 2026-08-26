using Core.Application.DTOs.HR.Leaves.LeaveType;
using Core.Domain.Entities.Leaves;

namespace Core.Application.Profiles
{
    public class LeaveTypeProfile : Profile
    {
        public LeaveTypeProfile()
        {
            CreateMap<LeaveType, CreateLeaveTypeDTO>().ReverseMap();
            CreateMap<LeaveType, UpdateLeaveTypeDTO>();
            CreateMap<UpdateLeaveTypeDTO, LeaveType>()
              .ForMember(x => x.Id, opt => opt.Ignore())
              .ForMember(x => x.CreatedAtUtc, opt => opt.Ignore())
              .ForMember(x => x.CreatedBy, opt => opt.Ignore());
            CreateMap<LeaveType, LeaveTypeDetailsDTO>().ReverseMap();
            CreateMap<LeaveType, LeaveTypeListDTO>().ReverseMap();
        }
    }
}
