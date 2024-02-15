using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeLeavesTaken : BaseClass
    {
        [Key]
        public Guid GuidEmployeeLeavesTakenId { get; set; }
        public Guid GuidEmployeeAllowedLeavesId { get; set; }
        public int NNoOfLeavesTaken { get; set; }
        public DateTime DtDateOfLeave { get; set; }

        //public virtual EmployeeAllowedLeaf GuidEmployeeAllowedLeaves { get; set; } = null!;
    }
}
