using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.DeletePosition
{
    public class DeletePositionCommandHandler : IRequestHandler<DeletePositionCommand, BaseCommandResponse>
    {
        private readonly IPositionRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public DeletePositionCommandHandler(IPositionRepository repository, IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public  async Task<BaseCommandResponse> Handle(DeletePositionCommand request, CancellationToken cancellationToken)
        {

            var validator = new DeletePositionCommandValidator();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = ValidationFailed,
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }
            var existingDepartment = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingDepartment is null)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = NotFound
                };
            }

            await _repository.DeleteAsync(existingDepartment, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = DeleteSuccess,
                Id = existingDepartment.Id
            };
        }
    }
}
