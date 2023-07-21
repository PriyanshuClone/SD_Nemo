using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblCompanyInfo
    {
        public TblCompanyInfo()
        {
            TblCompanyStatutoryIdentityNos = new HashSet<TblCompanyStatutoryIdentityNo>();
            TblEmployeeBasicDetails = new HashSet<TblEmployeeBasicDetail>();
            TblEsirules = new HashSet<TblEsirule>();
        }

        [Key]
        public Guid GuidCompanyId { get; set; }
        public string TCompanyName { get; set; } = null!;
        public string? TIndustry { get; set; }
        public string? TDateFormat { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public int NStatus { get; set; }
        public string TDateFieldSeperator { get; set; } = null!;

        public virtual ICollection<TblCompanyStatutoryIdentityNo> TblCompanyStatutoryIdentityNos { get; set; }
        public virtual ICollection<TblEmployeeBasicDetail> TblEmployeeBasicDetails { get; set; }
        public virtual ICollection<TblEsirule> TblEsirules { get; set; }
    }
}
