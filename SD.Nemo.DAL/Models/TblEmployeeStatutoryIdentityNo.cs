using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeStatutoryIdentityNo
    {
        [Key]
        public Guid GuidEmployeeStatutoryIdentityNoId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public string? TEmployeePanno { get; set; }
        public string? TEmployeePfno { get; set; }
        public string? TEmployeeUanno { get; set; }
        public string? TEmployeeEsino { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
    }
}
