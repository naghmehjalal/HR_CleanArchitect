using Core.Domain.Common;
namespace Core.Application.Common.Mapping;
public static class MappingExtensions
{
    public static IMappingExpression<TSource, TDest> IgnoreAuditFields<TSource, TDest>(
        this IMappingExpression<TSource, TDest> map) where TDest : AuditableEntity
        => map
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.CreatedBy, o => o.Ignore())
            .ForMember(d => d.ModifiedAtUtc, o => o.Ignore())
            .ForMember(d => d.ModifiedBy, o => o.Ignore())
            .ForMember(d => d.DeletedAtUtc, o => o.Ignore())
            .ForMember(d => d.DeletedBy, o => o.Ignore())
            .ForMember(d => d.IsDeleted, o => o.Ignore());
}