using AutoMapper;
using Core.Application.DTOs.HR.Organization.Department;
using Core.Domain.Entities.Organization;

namespace Core.Application.Profiles;

public class DepartmentProfile :Profile
{
    public DepartmentProfile()
    {
        CreateMap<Department,CreateDepartmentDTO>().ReverseMap();
        CreateMap<Department, UpdateDepartmentDTO>().ReverseMap();
        CreateMap<Department, DepartmentDetailsDTO>().ReverseMap();
        CreateMap<Department, DepartmentListDTO>().ReverseMap();
    }
}
