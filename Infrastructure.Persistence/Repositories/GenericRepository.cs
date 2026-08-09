using Core.Application.Exceptions;
using Core.Application.Contracts;
using Core.Application.IServices.SecurityManager;
using Core.Domain.Common;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly PersistenceContext _context;
    private readonly ICurrentUserService _currentUserService;
 
    public GenericRepository(PersistenceContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }
    public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _context.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }
    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        _context.Set<T>().Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        return entity != null;
    }

    public async Task<T> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var obj = await _context.Set<T>().FindAsync(id,cancellationToken);

        if (obj == null)
            throw new NotFoundException(typeof(T).Name, id);
        return obj;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var list = await _context.Set<T>().ToListAsync(cancellationToken);
        if (list == null)
            throw new NotFoundException(nameof(T));

        return list;
    }
    //-----------------------------------------------------
    //---------------------------------------------------------
    public T Get(Guid id)
    {
        var obj = _context.Set<T>().Find(id);

        if (obj == null)
            throw new NotFoundException(nameof(T), id);
        return obj;
    }

    public void Update(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        _context.SaveChangesAsync();
    }

    public T Create(T entity)
    {
        _context.AddAsync(entity);
        _context.SaveChangesAsync();
        return entity;
    }

    public void Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
        _context.SaveChangesAsync();
    }

    public bool Exist(Guid id)
    {
        var entity = Get(id);
        return entity != null;
    }

    public IReadOnlyList<T> GetAll()
    {
        var list = _context.Set<T>().ToList();
        if (list == null)
            throw new NotFoundException(nameof(T));

        return list;
    }
}