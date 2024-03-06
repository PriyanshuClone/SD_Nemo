using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class PerquisitesHead : BaseClass
    {
        //public TblPerquisitesHead()
        //{
        //    TblEmployeePerquisites = new HashSet<TblEmployeePerquisite>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PerquisitesHeadId")]
        public Guid Id { get; set; }
        public string PerquisitesHeadName { get; set; } = null!;
        public string PerquisitesDisplayName { get; set; }
        public int Status { get; set; }
        //public string RecordUpdatedOn { get; set; }
        //public string RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public Guid RecordUpdatedBy { get; set; }

        //public virtual ICollection<TblEmployeePerquisite> TblEmployeePerquisites { get; set; }
    }
}
