using Core.Application.IServices.SecurityManager;
using Core.Domain.Common;
using Core.Domain.Entities.Employees;
using Core.Domain.Entities.Leaves;
using Core.Domain.Entities.Organization;
using Core.Domain.Entities.Qualifications;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence.Context;
public class PersistenceContext : DbContext
{
    //private readonly ICurrentUserService _currentUser;
    //public PersistenceContext(DbContextOptions<PersistenceContext> options, ICurrentUserService currentUser)
    //    : base(options)
    //{
    //    _currentUser = currentUser;
    //}

    public PersistenceContext(
    DbContextOptions<PersistenceContext> options)
    : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<EmployeePosition> EmployeePositions { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<LeaveType> leaveTypes { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<Degree> Degrees { get; set; }
    public DbSet<Education> Educations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PersistenceContext).Assembly);

        base.OnModelCreating(modelBuilder);

    }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        //var userId = _currentUser.UserId;
        // TODO
        var userId = Guid.Parse("2bcfc86d-56bc-45b2-b62b-01690f2a756b");
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = now;
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.IsDeleted = false;
                    break;
                case EntityState.Modified:
                    entry.Entity.ModifiedAtUtc = now;
                    entry.Entity.ModifiedBy = userId;
                    entry.Entity.IsDeleted = false;
                    break;
                case EntityState.Deleted:
                    entry.Entity.DeletedAtUtc = now;
                    entry.Entity.DeletedBy = userId;
                    entry.Entity.IsDeleted = true;
                    break;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
    public override int SaveChanges()
    {
        var now = DateTime.UtcNow;
        //var userId = _currentUser.UserId;
        // TODO
        var userId = Guid.Parse("2bcfc86d-56bc-45b2-b62b-01690f2a756b");

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = now;
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.IsDeleted = false;
                    break;
                case EntityState.Modified:
                    entry.Entity.ModifiedAtUtc = now;
                    entry.Entity.ModifiedBy = userId;
                    entry.Entity.IsDeleted = false;
                    break;
                case EntityState.Deleted:
                    entry.Entity.DeletedAtUtc = now;
                    entry.Entity.DeletedBy = userId;
                    entry.Entity.IsDeleted = true;
                    break;
            }
        }
        return base.SaveChanges();
    }
}
