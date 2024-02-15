using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class PayHeadDeduction : BaseClass
    {
        //public TblPayHeadDeduction()
        //{
        //    TblEmployeeEsiDetails = new HashSet<TblEmployeeEsiDetail>();
        //    TblEmployeeLoanRecoveries = new HashSet<TblEmployeeLoanRecovery>();
        //    TblEmployeePfDetails = new HashSet<TblEmployeePfDetail>();
        //    TblEmployeeVpfDetails = new HashSet<TblEmployeeVpfDetail>();
        //}

        [Key]
        
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadDeductionId")]
        public Guid Id { get; set; }
        public string PayHeadDeductionName { get; set; } = null!;
        public string? PayHeadDeductionDisplayName { get; set; }

        //public virtual ICollection<TblEmployeeEsiDetail> TblEmployeeEsiDetails { get; set; }
        //public virtual ICollection<TblEmployeeLoanRecovery> TblEmployeeLoanRecoveries { get; set; }
        //public virtual ICollection<TblEmployeePfDetail> TblEmployeePfDetails { get; set; }
        //public virtual ICollection<TblEmployeeVpfDetail> TblEmployeeVpfDetails { get; set; }
    }
}
