using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeLeavesTaken
    {
        [Key]
        public Guid GuidEmployeeLeavesTakenId { get; set; }
        public Guid GuidEmployeeAllowedLeavesId { get; set; }
        public int NNoOfLeavesTaken { get; set; }
        public DateTime DtDateOfLeave { get; set; }

        public virtual TblEmployeeAllowedLeaf GuidEmployeeAllowedLeaves { get; set; } = null!;
    }
}
