using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeAllowedLeave : BaseClass
    {
        //public TblEmployeeAllowedLeave()
        //{
        //    TblEmployeeLeavesTakens = new HashSet<TblEmployeeLeavesTaken>();
        //}

        public Guid GuidEmployeeAllowedLeavesId { get; set; }
        public Guid GuidLeavesPolicyId { get; set; }
        public Guid GuidEmployeeId { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual LeavesPolicy GuidLeavesPolicy { get; set; } = null!;
        //public virtual ICollection<TblEmployeeLeavesTaken> TblEmployeeLeavesTakens { get; set; }
    }
}
