//using Core.Application.IServices.SecurityManager;
//using Core.Domain.Common;
//using Core.Domain.Entities.Employees;
//using Core.Domain.Entities.Leaves;
//using Core.Domain.Entities.Organization;
//using Core.Domain.Entities.Qualifications;
//using Microsoft.EntityFrameworkCore;
//namespace Infrastructure.Persistence.Context;
//public class PersistenceContext : DbContext
//{
//    public PersistenceContext(
//    DbContextOptions<PersistenceContext> options)
//    : base(options)
//    {
//    }

//    public DbSet<Employee> Employees { get; set; }
//    public DbSet<EmployeePosition> EmployeePositions { get; set; }
//    public DbSet<LeaveRequest> LeaveRequests { get; set; }
//    public DbSet<LeaveType> leaveTypes { get; set; }
//    public DbSet<Department> Departments { get; set; }
//    public DbSet<Position> Positions { get; set; }
//    public DbSet<Degree> Degrees { get; set; }
//    public DbSet<Education> Educations { get; set; }

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.ApplyConfigurationsFromAssembly(
//            typeof(PersistenceContext).Assembly);

//        base.OnModelCreating(modelBuilder);

//    }
//    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
//    {
//        var now = DateTime.UtcNow;
//        //var userId = _currentUser.UserId;
//        // TODO
//        var userId = Guid.Parse("2bcfc86d-56bc-45b2-b62b-01690f2a756b");
//        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
//        {
//            switch (entry.State)
//            {
//                case EntityState.Added:
//                    entry.Entity.CreatedAtUtc = now;
//                    entry.Entity.CreatedBy = userId;
//                    entry.Entity.IsDeleted = false;
//                    break;
//                case EntityState.Modified:
//                    entry.Entity.ModifiedAtUtc = now;
//                    entry.Entity.ModifiedBy = userId;
//                    entry.Entity.IsDeleted = false;
//                    break;
//                case EntityState.Deleted:
//                    entry.Entity.DeletedAtUtc = now;
//                    entry.Entity.DeletedBy = userId;
//                    entry.Entity.IsDeleted = true;
//                    break;
//            }
//        }
//        return base.SaveChangesAsync(cancellationToken);
//    }
//    public override int SaveChanges()
//    {
//        var now = DateTime.UtcNow;
//        //var userId = _currentUser.UserId;
//        // TODO
//        var userId = Guid.Parse("2bcfc86d-56bc-45b2-b62b-01690f2a756b");

//        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
//        {
//            switch (entry.State)
//            {
//                case EntityState.Added:
//                    entry.Entity.CreatedAtUtc = now;
//                    entry.Entity.CreatedBy = userId;
//                    entry.Entity.IsDeleted = false;
//                    break;
//                case EntityState.Modified:
//                    entry.Entity.ModifiedAtUtc = now;
//                    entry.Entity.ModifiedBy = userId;
//                    entry.Entity.IsDeleted = false;
//                    break;
//                case EntityState.Deleted:
//                    entry.Entity.DeletedAtUtc = now;
//                    entry.Entity.DeletedBy = userId;
//                    entry.Entity.IsDeleted = true;
//                    break;
//            }
//        }
//        return base.SaveChanges();
//    }
//}

using Core.Application.IServices.SecurityManager;
using Core.Domain.Common;
using Core.Domain.Common.Interfaces;
using Core.Domain.Entities.Employees;
using Core.Domain.Entities.Leaves;
using Core.Domain.Entities.Organization;
using Core.Domain.Entities.Qualifications;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Context;

public class PersistenceContext(
    DbContextOptions<PersistenceContext> options,
    ICurrentUserService currentUser) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeePosition> EmployeePositions => Set<EmployeePosition>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Degree> Degrees => Set<Degree>();
    public DbSet<Education> Educations => Set<Education>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PersistenceContext).Assembly);

        // فیلتر سراسری: رکوردهای حذف‌شده در هیچ Queryای برنمی‌گردند
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
                var property = System.Linq.Expressions.Expression.Property(parameter, nameof(AuditableEntity.IsDeleted));
                var filter = System.Linq.Expressions.Expression.Lambda(
                    System.Linq.Expressions.Expression.Not(property), parameter);
                entityType.SetQueryFilter(filter);
            }
        }

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditing();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditing();
        return base.SaveChanges();
    }

    private void ApplyAuditing()
    {
        var now = DateTimeOffset.UtcNow;
        var userId = currentUser.UserId; // Guid? مستقیم

        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = now;
                    entry.Entity.CreatedBy = userId;
                    break;

                case EntityState.Modified:
                    entry.Entity.ModifiedAtUtc = now;
                    entry.Entity.ModifiedBy = userId;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAtUtc = now;
                    entry.Entity.DeletedBy = userId;
                    break;
            }
        }
    }
}
