using AutoMapper;
using Core.Application.DTOs.HR.Employees.Employee;
using Core.Domain.Entities.Employees;

namespace Core.Application.Profiles;

public class EmployeeProfile: Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee,CreateEmployeeDTO>().ReverseMap();
        CreateMap<Employee, UpdateEmployeeDTO>().ReverseMap();
        CreateMap<Employee, EmployeeListDTO>().ReverseMap();
        CreateMap<Employee, EmployeeDetailsDTO>().ReverseMap();
    }
}
