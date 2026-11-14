using Core.Application.Common.Mapping;
using Core.Application.DTOs.HR.Employees.Employee;
using Core.Domain.Entities.Employees;

namespace Core.Application.Profiles;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        // خواندن
        CreateMap<Employee, EmployeeListDTO>();
        CreateMap<Employee, EmployeeDetailsDTO>();
        CreateMap<Employee, UpdateEmployeeDTO>();

        // نوشتن
        CreateMap<CreateEmployeeDTO, Employee>()
            .ForMember(x => x.RowVersion, opt => opt.Ignore());

        CreateMap<UpdateEmployeeDTO, Employee>()
            .ForMember(x => x.RowVersion, opt => opt.Ignore()) // جدا در Repository ست می‌شود
            .IgnoreAuditFields();
    }
}