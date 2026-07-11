namespace Core.Application.Contracts;
public interface IUnitOfWork
{
        Task SaveAsync(CancellationToken cancellationToken = default);
        void Save();
}
