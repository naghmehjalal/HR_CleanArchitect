using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition
{
    public class UpdatePositionCommandHandler : IRequestHandler<UpdatePositionCommand,BaseCommandResponse>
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

        public async Task<BaseCommandResponse> Handle(UpdatePositionCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdatePositionCommandValidator();
            var validatorResult = await validator.ValidateAsync(request,cancellationToken);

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

            var existingPosition = await _repository.GetByIdAsync(request.UpdatePositionDTO.Id);
            if (existingPosition == null)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = NotFound
                };
            }

            _mapper.Map(request.UpdatePositionDTO, existingPosition);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = UpdateSuccess,
                Id = existingPosition.Id
            };
        }
    }
}
