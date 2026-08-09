using Core.Application.DTOs.HR.Qualifications.Education;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationList
{
    public class GetEducationListQueryHandler : IRequestHandler<GetEducationListQuery,IReadOnlyList<EducationListDTO>>
    {
        private readonly IEducationRepository _repository;
        private readonly IMapper _mapper;

        public GetEducationListQueryHandler(IEducationRepository repository
            , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<EducationListDTO>> Handle(GetEducationListQuery request, CancellationToken cancellationToken)
        {
            var educationList = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IReadOnlyList<EducationListDTO>>(educationList);
        }
    }
}
