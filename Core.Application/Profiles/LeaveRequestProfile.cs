using Core.Application.Common.Mapping;
using Core.Application.DTOs.HR.Leaves.LeaveRequest;
using Core.Domain.Entities.Leaves;

namespace Core.Application.Profiles;

public class LeaveRequestProfile : Profile
{
    public LeaveRequestProfile()
    {
        // خواندن
        CreateMap<LeaveRequest, LeaveRequestListDTO>()
            .ForMember(d => d.EmployeeName,
                o => o.MapFrom(s => s.Employee.FirstName + " " + s.Employee.LastName))
            .ForMember(d => d.LeaveTypeName, o => o.MapFrom(s => s.LeaveType.Name));

        CreateMap<LeaveRequest, LeaveRequestDetailsDTO>()
            .ForMember(d => d.EmployeeName,
                o => o.MapFrom(s => s.Employee.FirstName + " " + s.Employee.LastName))
            .ForMember(d => d.LeaveTypeName, o => o.MapFrom(s => s.LeaveType.Name));

        CreateMap<LeaveRequest, UpdateLeaveRequestDTO>();

        // نوشتن
        CreateMap<CreateLeaveRequestDTO, LeaveRequest>()
            .IgnoreAuditFields()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Employee, o => o.Ignore())
            .ForMember(d => d.LeaveType, o => o.Ignore());

        CreateMap<UpdateLeaveRequestDTO, LeaveRequest>()
            .IgnoreAuditFields()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.EmployeeId, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Employee, o => o.Ignore())
            .ForMember(d => d.LeaveType, o => o.Ignore());
    }
}