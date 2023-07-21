using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeEducationDetail
    {
        [Key]
        public Guid GuidEmployeeEducationDetailsId { get; set; }
        public Guid? GuidEmployeeId { get; set; }
        public string? TEmployeeQualification { get; set; }
        public int? NEmployeeYearOfPassing { get; set; }
        public string? TEmployeeBoardOrUniversity { get; set; }
        public decimal? DEmployeePercentageSecured { get; set; }
        public decimal? DEmployeeCgpasecured { get; set; }
        public string? TEmployeeCertificateImage { get; set; }
        public string? TEmployeeMarksheetImage { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblEmployeeBasicDetail? GuidEmployee { get; set; }
    }
}
