using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition
{
    public class UpdatePositionCommandHandler : IRequestHandler<UpdatePositionCommand, Result>
    {
        private readonly IPositionRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
       
        public UpdatePositionCommandHandler(IPositionRepository repository, IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdatePositionCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdatePositionCommandValidator();
            var validatorResult = await validator.ValidateAsync(request,cancellationToken);

            if (!validatorResult.IsValid)
                return Result<Guid>.Failure(Error.Validation("UpdatePositionCommand", validatorResult));

            var existingPosition = await _repository.GetByIdAsync(request.UpdatePositionDTO.Id);
            if (existingPosition == null)
                return Result<Guid>.Failure(Error.NotFound("UpdatePositionCommand", request.Id));

            _mapper.Map(request.UpdatePositionDTO, existingPosition);
            await _unitOfWork.SaveAsync(cancellationToken);
            return Result<Guid>.Success();
        }
    }
}
