using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Result<Guid>>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateEmployeeCommandHandler(IEmployeeRepository repository, IMapper mapper,
        IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateEmployeeCommandvalidator();
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return Result<Guid>.Failure(
                Error.Validation("CreateEmployeeCommand", validationResult));

            }
            var employee = _mapper.Map<Domain.Entities.Employees.Employee>(request.CreateEmployeeDTO);
            await _repository.CreateAsync(employee,cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);

            return Result<Guid>.Success(employee.Id);
        }
    }
}
