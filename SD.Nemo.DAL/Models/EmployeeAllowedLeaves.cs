//using SD.Nemo.DAL.Migrations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeAllowedLeaves
    {
        //public TblEmployeeAllowedLeave()
        //{
        //    TblEmployeeLeavesTakens = new HashSet<TblEmployeeLeavesTaken>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public Guid EmployeeAllowedLeavesId { get; set; }
        public Guid LeavesPolicyId { get; set; }

        [ForeignKey(nameof(LeavesPolicyId))]
        public LeavesPolicy LeavesPolicy { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual LeavesPolicy GuidLeavesPolicy { get; set; } = null!;
        //public virtual ICollection<TblEmployeeLeavesTaken> TblEmployeeLeavesTakens { get; set; }
    }
}
