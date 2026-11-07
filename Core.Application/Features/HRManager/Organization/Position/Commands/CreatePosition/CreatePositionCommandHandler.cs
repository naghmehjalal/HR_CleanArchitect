using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Organization.Position.Commands.CreatePosition;

public class CreatePositionCommandHandler : IRequestHandler<CreatePositionCommand, Result<Guid>>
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

    public async Task<Result<Guid>> Handle(CreatePositionCommand request, CancellationToken cancellationToken)
    {
        //var validator = new CreatePositionCommandValidator();
        //var validatorResult = await validator.ValidateAsync(request, cancellationToken);
        //if (!validatorResult.IsValid)
        //{
        //    return Result<Guid>.Failure(
        //    Error.Validation("CreatePositionCommand", validatorResult));
        //}

        var position = _mapper.Map<Domain.Entities.Organization.Position>(request.CreatePositionDTO);
        await _repository.CreateAsync(position, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(position.Id);

    }
}
