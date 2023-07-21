using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblLeavesPolicy
    {
        public TblLeavesPolicy()
        {
            TblEmployeeAllowedLeaves = new HashSet<TblEmployeeAllowedLeaf>();
        }

        [Key]
        public Guid GuidLeavesPolicyId { get; set; }
        public Guid GuidLeavesTypeId { get; set; }
        public int NNoOfLeavesAllowed { get; set; }
        public string TFrequency { get; set; } = null!;

        public virtual TblLeavesType GuidLeavesType { get; set; } = null!;
        public virtual ICollection<TblEmployeeAllowedLeaf> TblEmployeeAllowedLeaves { get; set; }
    }
}
