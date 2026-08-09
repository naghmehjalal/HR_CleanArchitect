using Core.Application.DTOs.HR.Employees.Employee;
using Core.Domain.Entities.Employees;
namespace Core.Application.Profiles;
public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, CreateEmployeeDTO>().ReverseMap();
        CreateMap<UpdateEmployeeDTO, Employee>()
       .ForMember(x => x.Id, opt => opt.Ignore())
       .ForMember(x => x.CreatedAtUtc, opt => opt.Ignore())
       .ForMember(x => x.CreatedBy, opt => opt.Ignore());
        CreateMap<Employee, UpdateEmployeeDTO>();
        CreateMap<Employee, EmployeeListDTO>().ReverseMap();
        CreateMap<Employee, EmployeeDetailsDTO>().ReverseMap();
    }
}
