using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeePersonalDetail
    {
        [Key]
        public Guid GuidEmployeePersonalDetailsId { get; set; }
        public Guid? GuidEmployeeId { get; set; }
        public DateTime? DtEmployeeDob { get; set; }
        public int NGenderId { get; set; }
        public DateTime DtEmployeeDoj { get; set; }
        public DateTime? DtEmployeeDoe { get; set; }
        public int? NMaritalStatus { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public string TEmployeeNationality { get; set; } = null!;
        public string? TEmployeeBloodGroup { get; set; }
        public string? TEmployeePhoto { get; set; }
    }
}
