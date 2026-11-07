//using Core.Application.Exceptions;
//using Core.Application.Contracts;
//using Core.Application.IServices.SecurityManager;
//using Core.Domain.Common;
//using Infrastructure.Persistence.Context;
//using Microsoft.EntityFrameworkCore;

//namespace Infrastructure.Persistence.Repositories;

//public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
//{
//    private readonly PersistenceContext _context;
//    private readonly ICurrentUserService _currentUserService;

//    public GenericRepository(PersistenceContext context, ICurrentUserService currentUserService)
//    {
//        _context = context;
//        _currentUserService = currentUserService;
//    }
//    public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
//    {
//        await _context.AddAsync(entity, cancellationToken);
//        await _context.SaveChangesAsync(cancellationToken);
//        return entity;
//    }
//    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
//    {
//        _context.Entry(entity).State = EntityState.Modified;
//        await _context.SaveChangesAsync(cancellationToken);
//    }

//    public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
//    {
//        _context.Set<T>().Remove(entity);
//        await _context.SaveChangesAsync(cancellationToken);
//    }

//    public async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken = default)
//    {
//        var entity = await GetByIdAsync(id, cancellationToken);
//        return entity != null;
//    }

//    public async Task<T> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
//    {
//        var obj = await _context.Set<T>().FindAsync(id, cancellationToken);

//        if (obj == null)
//            throw new NotFoundException(typeof(T).Name, id);
//        return obj;
//    }

//    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
//    {
//        var list = await _context.Set<T>().ToListAsync(cancellationToken);
//        if (list == null)
//            throw new NotFoundException(nameof(T));

//        return list;
//    }
//    //-----------------------------------------------------
//}

using Core.Application.Contracts;
using Core.Domain.Common;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GenericRepository<T>(PersistenceContext context) : IGenericRepository<T>
    where T : BaseEntity
{
    protected readonly PersistenceContext Context = context;

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await Context.Set<T>().FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Context.Set<T>().AsNoTracking().ToListAsync(cancellationToken);

    public async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken = default)
        => await Context.Set<T>().AnyAsync(e => e.Id == id, cancellationToken);

    public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await Context.Set<T>().AddAsync(entity, cancellationToken);
        return entity;
    }

    public Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        Context.Set<T>().Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        Context.Set<T>().Remove(entity);
        return Task.CompletedTask;
    }
}