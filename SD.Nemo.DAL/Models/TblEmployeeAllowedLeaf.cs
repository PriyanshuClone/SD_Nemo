using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeAllowedLeaf
    {
        public TblEmployeeAllowedLeaf()
        {
            TblEmployeeLeavesTakens = new HashSet<TblEmployeeLeavesTaken>();
        }

        [Key]
        public Guid GuidEmployeeAllowedLeavesId { get; set; }
        public Guid GuidLeavesPolicyId { get; set; }
        public Guid GuidEmployeeId { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblLeavesPolicy GuidLeavesPolicy { get; set; } = null!;
        public virtual ICollection<TblEmployeeLeavesTaken> TblEmployeeLeavesTakens { get; set; }
    }
}
