using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.DeleteDegree
{
    public class DeleteDegreeCommandHandler : IRequestHandler<DeleteDegreeCommand, Result>
    {

        private readonly IDegreeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDegreeCommandHandler(IDegreeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
           _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteDegreeCommand request, CancellationToken cancellationToken)
        {
            //var validator = new DeleteDegreeCommandValidator();
            //var validationResult = await validator.ValidateAsync(
            //    request,
            //    cancellationToken);

            //if (!validationResult.IsValid)
            //    return Result.Failure(Error.Validation("DeleteDegreeCommand", validationResult));

            var existingDegree = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingDegree is null)
                return Result.Failure(Error.NotFoundById("DeleteDegreeCommand", request.Id));

            await _repository.DeleteAsync(existingDegree, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return Result.Success();
        }
    }
}
