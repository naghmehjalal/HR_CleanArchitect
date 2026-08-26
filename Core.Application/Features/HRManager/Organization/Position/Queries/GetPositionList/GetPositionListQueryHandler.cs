using Core.Application.DTOs.HR.Organization.Position;

namespace Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionList
{
    public class GetPositionListQueryHandler : IRequestHandler<GetPositionListQuery, IReadOnlyList<PositionListDTO>>
    {
        private readonly IPositionRepository _repository;
        private readonly IMapper _mapper;
        public GetPositionListQueryHandler(IPositionRepository repository
            , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IReadOnlyList<PositionListDTO>> Handle(GetPositionListQuery request, CancellationToken cancellationToken)
        {
            var positionList = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IReadOnlyList<PositionListDTO>>(positionList);
        }
    }
}
