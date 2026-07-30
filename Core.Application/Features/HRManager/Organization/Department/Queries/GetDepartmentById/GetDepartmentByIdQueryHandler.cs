using Core.Application.DTOs.HR.Organization.Department;
using Core.Application.Exceptions;

namespace Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentById
{
    public class GetDepartmentByIdQueryHandler : IRequestHandler<GetDepartmentByIdQuery,DepartmentDetailsDTO>
    {
        private readonly IDepartmentRepository _repository;
        private readonly IMapper _mapper;

        public GetDepartmentByIdQueryHandler(IDepartmentRepository repository
            , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<DepartmentDetailsDTO> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
        {
            var department = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (department == null)
                throw new NotFoundException(nameof(Department), request.Id);

            return _mapper.Map<DepartmentDetailsDTO>(department);
        }

    }
}
