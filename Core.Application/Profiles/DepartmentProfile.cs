using Core.Application.DTOs.HR.Organization.Department;
using Core.Domain.Entities.Organization;
namespace Core.Application.Profiles;
public class DepartmentProfile : Profile
{
    public DepartmentProfile()
    {
        // خواندن
        CreateMap<Department, DepartmentListDTO>();
        CreateMap<Department, DepartmentDetailsDTO>();
        CreateMap<Department, UpdateDepartmentDTO>();

        // نوشتن
        CreateMap<CreateDepartmentDTO, Department>();

        CreateMap<UpdateDepartmentDTO, Department>();
    }
}