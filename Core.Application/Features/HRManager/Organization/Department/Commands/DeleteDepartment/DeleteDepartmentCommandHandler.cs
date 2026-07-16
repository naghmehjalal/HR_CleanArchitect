using AutoMapper;
using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;
using Core.Application.Responses;
using MediatR;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.DeleteDepartment;

public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, BaseCommandResponse>
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDepartmentCommandHandler(IDepartmentRepository repository, IMapper mapper,
    IUnitOfWork unitOfWork)
    {
        _repository=repository;
        _mapper=mapper;
        _unitOfWork=unitOfWork;
    }

    public async Task<BaseCommandResponse> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var validator = new DeleteDepartmentCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = CreateFailed,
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
