using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeAllowedLeaf : BaseClass
    {
        //public TblEmployeeAllowedLeaf()
        //{
        //    TblEmployeeLeavesTakens = new HashSet<TblEmployeeLeavesTaken>();
        //}

        [Key]
        public Guid GuidEmployeeAllowedLeavesId { get; set; }
        public Guid GuidLeavesPolicyId { get; set; }
        public Guid GuidEmployeeId { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual LeavesPolicy GuidLeavesPolicy { get; set; } = null!;
        //public virtual ICollection<TblEmployeeLeavesTaken> TblEmployeeLeavesTakens { get; set; }
    }
}
