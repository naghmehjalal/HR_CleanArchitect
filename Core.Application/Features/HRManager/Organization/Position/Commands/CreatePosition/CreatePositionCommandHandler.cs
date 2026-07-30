using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.CreatePosition;

public class CreatePositionCommandHandler : IRequestHandler<CreatePositionCommand, BaseCommandResponse>
{
    private readonly IPositionRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    public CreatePositionCommandHandler(IPositionRepository repository, IMapper mapper,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseCommandResponse> Handle(CreatePositionCommand request, CancellationToken cancellationToken)
    {
        var validator = new CreatePositionCommandValidator();
        var validatorResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validatorResult.IsValid)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = CreateFailed,
                Errors = validatorResult.Errors
                        .Select(e => e.ErrorMessage)
                        .ToList()
            };
        }

        var position = _mapper.Map<Domain.Entities.Organization.Position>(request.CreatePositionDTO);
        await _repository.CreateAsync(position, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return new BaseCommandResponse
        {
            Success = true,
            Message = CreateSuccess,
            Id = position.Id
        };
    }
}
