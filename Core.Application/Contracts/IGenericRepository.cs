using Core.Domain.Common;
namespace Core.Application.Contracts;
public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T> GetByIdAsync(Guid id,CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken = default);
    Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);

    //----------------------------------------------
    T Get(Guid id);
    void Update(T entity);
    public T Create(T entity);
    public void Delete(T entity);
    public bool Exist(Guid id);
    public IReadOnlyList<T> GetAll();

}
