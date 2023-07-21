using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeIdentificationProof
    {
        [Key]
        public Guid GuidEmployeeIdentificationProofId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public string TEmployeeIdentificationType { get; set; } = null!;
        public string TEmployeeIdentificationNo { get; set; } = null!;
        public string? TEmployeeIdentificationProofImage { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
    }
}
