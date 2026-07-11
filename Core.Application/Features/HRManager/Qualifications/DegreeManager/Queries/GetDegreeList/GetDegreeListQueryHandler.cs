using AutoMapper;
using Core.Application.Contracts.Persistence;
using Core.Application.DTOs.HR.Qualifications.Degree;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeList
{
    public class GetDegreeListQueryHandler : IRequestHandler<GetDegreeListQuery, IReadOnlyList<DegreeListDTO>>
    {
        private readonly IDegreeRepository _repository;
        private readonly IMapper _mapper;

        public GetDegreeListQueryHandler(IDegreeRepository repository
            , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<DegreeListDTO>> Handle(GetDegreeListQuery request, CancellationToken cancellationToken)
        {
            var degreeList = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IReadOnlyList<DegreeListDTO>>(degreeList);
        }
    }
}
