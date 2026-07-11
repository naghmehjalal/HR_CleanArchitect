using AutoMapper;
using Core.Application.Contracts.Persistence;
using Core.Application.DTOs.HR.Qualifications.Degree;
using Core.Application.DTOs.HR.Qualifications.Education;
using Core.Application.Exceptions;
using Core.Domain.Entities.Qualifications;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationById
{
    public class GetEducationByIdQueryHandler : IRequestHandler<GetEducationByIdQuery, EducationDetailsDTO>
    {

        private readonly IDegreeRepository _repository;
        private readonly IMapper _mapper;

        public GetEducationByIdQueryHandler(IDegreeRepository repository
            , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<EducationDetailsDTO> Handle(GetEducationByIdQuery request, CancellationToken cancellationToken)
        {
            var eduction = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (eduction == null)
                throw new NotFoundException(nameof(Education), request.Id);

            return _mapper.Map<EducationDetailsDTO>(eduction);
        }
    }
}
