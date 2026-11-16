using Core.Application.Common.Mapping;
using Core.Application.DTOs.HR.Leaves.LeaveType;
using Core.Domain.Entities.Leaves;

namespace Core.Application.Profiles;

public class LeaveTypeProfile : Profile
{
    public LeaveTypeProfile()
    {
        // Command → Entity
        CreateMap<CreateLeaveTypeDTO, LeaveType>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.LeaveRequests, opt => opt.Ignore())
            .IgnoreAuditFields();

        CreateMap<UpdateLeaveTypeDTO, LeaveType>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.LeaveRequests, opt => opt.Ignore())
            .IgnoreAuditFields();

        // Entity → DTO
        CreateMap<LeaveType, UpdateLeaveTypeDTO>();
        CreateMap<LeaveType, LeaveTypeDetailsDTO>();
        CreateMap<LeaveType, LeaveTypeListDTO>();
    }
}