using Core.Application.DTOs.HR.Organization.Department;
using Core.Application.DTOs.HR.Organization.Position;
using Core.Application.Exceptions;
using Core.Domain.Entities.Organization;

namespace Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionById;

public class GetPositionByIdQueryHandler : IRequestHandler<GetPositionByIdQuery,PositionDetailsDTO>
{
    private readonly IPositionRepository _repository;
    private readonly IMapper _mapper;
    public GetPositionByIdQueryHandler(IPositionRepository repository
                        ,IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PositionDetailsDTO> Handle(GetPositionByIdQuery request, CancellationToken cancellationToken)
    {
        var position = await _repository.GetByIdAsync(request.Id,cancellationToken);
        if (position == null)
            throw new NotFoundException(nameof(Position), request.Id);

        return _mapper.Map<PositionDetailsDTO>(position);

    }
}
