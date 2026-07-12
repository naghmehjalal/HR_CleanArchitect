using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Common.Interfaces
{
    public interface IAuditableEntity
    {
        public DateTimeOffset CreatedAtUtc { get; set; }
        public Guid? CreatedBy { get; set; }
        //-----------------------------------
        public DateTimeOffset? ModifiedAtUtc { get; set; }
        public Guid? ModifiedBy { get; set; }
        //-----------------------------------
        public DateTimeOffset? DeletedAtUtc { get; set; }
        public Guid? DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}
