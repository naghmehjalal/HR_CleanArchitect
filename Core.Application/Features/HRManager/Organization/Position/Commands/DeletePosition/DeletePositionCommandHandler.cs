using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Organization.Position.Commands.DeletePosition
{
    public class DeletePositionCommandHandler : IRequestHandler<DeletePositionCommand, Result>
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

        public  async Task<Result> Handle(DeletePositionCommand request, CancellationToken cancellationToken)
        {

            //var validator = new DeletePositionCommandValidator();
            //var validationResult = await validator.ValidateAsync(request, cancellationToken);

            //if (!validationResult.IsValid)
            //    return Result.Failure(Error.Validation("DeletePositionCommand", validationResult));

            var existingDepartment = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingDepartment is null)
                return Result.Failure(Error.NotFoundById("DeletePositionCommand", request.Id));

            await _repository.DeleteAsync(existingDepartment, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return Result.Success();
        }
    }
}
