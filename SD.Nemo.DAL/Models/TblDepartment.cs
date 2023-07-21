using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblDepartment
    {
        public TblDepartment()
        {
            TblEmployeeBasicDetails = new HashSet<TblEmployeeBasicDetail>();
        }

        [Key]
        public int NDepartmentId { get; set; }
        public string TDepartmentName { get; set; } = null!;
        public int NDepartmentCode { get; set; }
        public string? TDescription { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual ICollection<TblEmployeeBasicDetail> TblEmployeeBasicDetails { get; set; }
    }
}
