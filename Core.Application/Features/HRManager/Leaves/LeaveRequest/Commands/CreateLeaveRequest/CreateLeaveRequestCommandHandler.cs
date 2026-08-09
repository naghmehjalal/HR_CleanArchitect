using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CreateLeaveRequest
{
    public class CreateLeaveRequestCommandHandler : IRequestHandler<CreateLeaveRequestCommand, Result<Guid>>
    {

        private readonly ILeaveRequestRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateLeaveRequestCommandHandler(ILeaveRequestRepository repository,
            IMapper mapper, IUnitOfWork unitOfWork)
        {
            _repository=repository;
            _mapper=mapper;
            _unitOfWork=unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateLeaveRequestCommandValidator();
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return Result<Guid>.Failure(
               Error.Validation("CreateLeaveRequestCommand", validationResult));
                //return new BaseCommandResponse
                //{
                //    Success = false,
                //    Message = CreateFailed,
                //    Errors = validationResult.Errors
                //    .Select(x => x.ErrorMessage)
                //    .ToList()
                //};
            }
            var leave = _mapper.Map<Domain.Entities.Leaves.LeaveRequest>(request.CreateLeaveRequestDTO);
            await _repository.CreateAsync(leave, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);

            return Result<Guid>.Success(leave.Id);
            //return new BaseCommandResponse
            //{
            //    Success = true,
            //    Message = CreateSuccess,
            //    Id = leave.Id
            //};
        }
    }
}
