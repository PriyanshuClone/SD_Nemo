using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeNominee
    {
        [Key]
        public Guid GuidEmployeeNomineeId { get; set; }
        public Guid GuidEmployeeFamilyDetailId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidEmployeeNomineeTypeId { get; set; }
        public decimal DNomineePercentOfShare { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblEmployeeFamilyDetail GuidEmployeeFamilyDetail { get; set; } = null!;
        public virtual TblEmployeeNomineeType GuidEmployeeNomineeType { get; set; } = null!;
    }
}
