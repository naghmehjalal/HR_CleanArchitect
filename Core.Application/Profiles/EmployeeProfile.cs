using AutoMapper;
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
            .ForMember(x => x.CreatedAtUtc, opt => opt.Ignore())
            .ForMember(x => x.CreatedBy, opt => opt.Ignore())
            .ForMember(x => x.ModifiedAtUtc, opt => opt.Ignore())
            .ForMember(x => x.ModifiedBy, opt => opt.Ignore())
            .ForMember(x => x.DeletedAtUtc, opt => opt.Ignore())
            .ForMember(x => x.DeletedBy, opt => opt.Ignore())
            .ForMember(x => x.IsDeleted, opt => opt.Ignore());
    }
}