using Core.Application.Common.Mapping;
using Core.Application.DTOs.HR.Employees.EmployeePosition;
using Core.Domain.Entities.Employees;

namespace Core.Application.Profiles;

public class EmployeePositionProfile : Profile
{
    public EmployeePositionProfile()
    {
        // خواندن
        CreateMap<EmployeePosition, EmployeePositionListDTO>()
            .ForMember(d => d.EmployeeName,
                o => o.MapFrom(s => s.Employee.FirstName + " " + s.Employee.LastName))
            .ForMember(d => d.PositionTitle, o => o.MapFrom(s => s.Position.Title));

        CreateMap<EmployeePosition, EmployeePositionDetailsDTO>()
            .ForMember(d => d.EmployeeName,
                o => o.MapFrom(s => s.Employee.FirstName + " " + s.Employee.LastName))
            .ForMember(d => d.PositionTitle, o => o.MapFrom(s => s.Position.Title));

        CreateMap<EmployeePosition, UpdateEmployeePositionDTO>();

        // نوشتن
        CreateMap<CreateEmployeePositionDTO, EmployeePosition>()
            .IgnoreAuditFields()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Employee, o => o.Ignore())
            .ForMember(d => d.Position, o => o.Ignore());

        CreateMap<UpdateEmployeePositionDTO, EmployeePosition>()
            .IgnoreAuditFields()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.EmployeeId, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Employee, o => o.Ignore())
            .ForMember(d => d.Position, o => o.Ignore());
    }
}