using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.UpdateLeaveType
{
    public class UpdateLeaveTypeCommandHandler : IRequestHandler<UpdateLeaveTypeCommand, Result>
    {
        private readonly ILeaveTypeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLeaveTypeCommandHandler(ILeaveTypeRepository repository,
            IMapper mapper, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateLeaveTypeCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateLeaveTypeCommandValidator();
            var validatorResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validatorResult.IsValid)
                return Result<Guid>.Failure(Error.Validation("UpdateLeaveTypeCommand", validatorResult));

            var existingLeave = await _repository.GetByIdAsync(request.UpdateLeaveTypeDTO.Id);
            if (existingLeave == null)
                return Result<Guid>.Failure(Error.NotFound("UpdateLeaveTypeCommand", request.Id));

            _mapper.Map(request.UpdateLeaveTypeDTO, existingLeave);
            await _unitOfWork.SaveAsync(cancellationToken);
            return Result<Guid>.Success();
        }
    }
}
