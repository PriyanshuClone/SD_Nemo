using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class PayHeadDetail : BaseClass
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
        [Column("PayHeadDetailId")]
        public Guid PayHeadDetailId { get; set; }
        //public string PayHeadCalculationBasedOnFixedOrPercent { get; set; } = null!;
        //public string PayHeadValue { get; set; } = null!;
        //public Guid? GuidPayHeadIdToCalculatePercentOn { get; set; }
        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public string CalculationType { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;


        //public Guid CustomFormulaId { get; set; }

        //[ForeignKey(nameof(CustomFormulaId))]
        //public CustomFormula CustomFormula { get; set; }
        //public int Status { get; set; }


        public virtual ICollection<PayHeadCalculation> PayHeadCalculations { get; set; }


        //public virtual ICollection<TblEmployeeEsiDetail> TblEmployeeEsiDetails { get; set; }
        //public virtual ICollection<TblEmployeeLoanRecovery> TblEmployeeLoanRecoveries { get; set; }
        //public virtual ICollection<TblEmployeePfDetail> TblEmployeePfDetails { get; set; }
        //public virtual ICollection<TblEmployeeVpfDetail> TblEmployeeVpfDetails { get; set; }
    }
}
