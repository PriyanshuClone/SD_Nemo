using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class PerquisitesHead : BaseClass
    {
        //public TblPerquisitesHead()
        //{
        //    TblEmployeePerquisites = new HashSet<TblEmployeePerquisite>();
        //}

        [Key]
        public Guid GuidPerquisitesHeadId { get; set; }
        public string TPerquisitesHeadName { get; set; } = null!;
        public string? TPerquisitesDisplayName { get; set; }
        public int NStatus { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual ICollection<TblEmployeePerquisite> TblEmployeePerquisites { get; set; }
    }
}
