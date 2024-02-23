using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeVpfDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeVpfDetailsId")]
        public Guid Id { get; set; }
        //public Guid EmployeeVpfDetailsId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        //public Guid PayHeadDeductionId { get; set; }
        //[ForeignKey(nameof(PayHeadDeductionId))]
        //public PayHeadDeduction PayHeadDeduction { get; set; }
        public string EmployeeVpfEffectiveDate { get; set; }
        public string EmployeeVpfFixedOrPercent { get; set; } = null!;
        public decimal? EmployeeVpfAmount { get; set; }
        public decimal? EmployeeVpfPercent { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual PayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
