using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeStatutoryIdentityNo : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeStatutoryIdentityNoId")]
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? EmployeePanno { get; set; }
        public string? TDSRegime { get; set; }
        public string? EmployeePfno { get; set; }
        public string? EmployeeUanno { get; set; }
        public string? EmployeeEsino { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
    }
}
