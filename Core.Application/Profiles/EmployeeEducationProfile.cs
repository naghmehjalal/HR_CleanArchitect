using Core.Application.DTOs.HR.Employees.EmployeeEducation;
using Core.Domain.Entities.Employees;

namespace Core.Application.Profiles;

public class EmployeeEducationProfile : Profile
{
    public EmployeeEducationProfile()
    {
        // Create: همه‌ی فیلدها از DTO می‌آیند، فقط Id توسط دیتابیس/entity ساخته می‌شود
        CreateMap<CreateEmployeeEducationDTO, EmployeeEducation>()
            .ForMember(d => d.Id, o => o.Ignore());

        // Update: EmployeeId و Id تغییر نمی‌کنند
        CreateMap<UpdateEmployeeEducationDTO, EmployeeEducation>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.EmployeeId, o => o.Ignore());

        // خواندن
        CreateMap<EmployeeEducation, EmployeeEducationListDTO>();
        CreateMap<EmployeeEducation, EmployeeEducationDetailsDTO>();
        CreateMap<EmployeeEducation, UpdateEmployeeEducationDTO>();
    }
}
