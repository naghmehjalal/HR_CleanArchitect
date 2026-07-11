using AutoMapper;
using Core.Application.DTOs.HR.Employees.EmployeePosition;
using Core.Domain.Entities.Employees;

namespace Core.Application.Profiles;

public class EmployeePositionProfile:Profile
{
    public EmployeePositionProfile()
    {
        CreateMap<EmployeePosition, CreateEmployeePositionDTO>().ReverseMap();
        CreateMap<EmployeePosition, UpdateEmployeePositionDTO>().ReverseMap();
        CreateMap<EmployeePosition, EmployeePositionDetailsDTO>().ReverseMap();
        CreateMap<EmployeePosition, EmployeePositionListDTO>().ReverseMap();
    }
}
