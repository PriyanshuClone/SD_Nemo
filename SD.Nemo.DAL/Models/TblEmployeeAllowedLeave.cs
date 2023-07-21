using System;
using System.Collections.Generic;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeAllowedLeave
    {
        public TblEmployeeAllowedLeave()
        {
            TblEmployeeLeavesTakens = new HashSet<TblEmployeeLeavesTaken>();
        }

        public Guid GuidEmployeeAllowedLeavesId { get; set; }
        public Guid GuidLeavesPolicyId { get; set; }
        public Guid GuidEmployeeId { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblLeavesPolicy GuidLeavesPolicy { get; set; } = null!;
        public virtual ICollection<TblEmployeeLeavesTaken> TblEmployeeLeavesTakens { get; set; }
    }
}
