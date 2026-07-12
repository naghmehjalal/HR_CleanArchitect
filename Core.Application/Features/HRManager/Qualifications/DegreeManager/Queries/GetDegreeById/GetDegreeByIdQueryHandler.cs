using AutoMapper;
using Core.Application.Contracts.Persistence;
using Core.Application.DTOs.HR.Qualifications.Degree;
using Core.Application.Exceptions;
using Core.Domain.Entities.Qualifications;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeDetails
{
    public class GetDegreeByIdQueryHandler : IRequestHandler<GetDegreeByIdQuery, DegreeDetailsDTO>
    {
        private readonly IDegreeRepository _repository;
        private readonly IMapper _mapper;

        public GetDegreeByIdQueryHandler(IDegreeRepository repository
            , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

       public async Task<DegreeDetailsDTO> Handle(GetDegreeByIdQuery request, CancellationToken cancellationToken)
        {
           var degree= await _repository.GetByIdAsync(request.Id, cancellationToken);
           if (degree == null)
                throw new NotFoundException(nameof(Degree),request.Id);

            return _mapper.Map<DegreeDetailsDTO>(degree);
        }
    }
}
