using Core.Domain.Common;
namespace Core.Application.Contracts;
public interface IConcurrencyRepository<T> where T : ConcurrencyEntity
{
    void SetOriginalRowVersion(T entity, byte[] rowVersion);
}