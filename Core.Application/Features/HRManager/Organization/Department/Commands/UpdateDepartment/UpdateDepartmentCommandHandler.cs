using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment
{
    public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Result>
    {
        private readonly IDepartmentRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDepartmentCommandHandler(IDepartmentRepository repository, IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            //var validator = new UpdateDepartmentCommandValidator();
            //var validatorResult = await validator.ValidateAsync(request, cancellationToken);

            //if (!validatorResult.IsValid)
            //    return Result<Guid>.Failure(Error.Validation("UpdateDepartmentCommand", validatorResult));

            var existingDepartment = await _repository.GetByIdAsync(request.Id);
            if (existingDepartment == null)
                return Result<Guid>.Failure(Error.NotFoundById("UpdateDepartmentCommand", request.Id));

            _mapper.Map(request.UpdateDepartmentDTO, existingDepartment);
            await _unitOfWork.SaveAsync(cancellationToken);
            return Result<Guid>.Success();
        }
    }
}
