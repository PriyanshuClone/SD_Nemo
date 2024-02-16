using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ItOtherSourcesOfIncomeAmount : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItOtherSourcesOfIncomeAmountId")]
        public Guid Id { get; set; }
        //public Guid ItOtherSourcesOfIncomeAmountId { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear UtilityFinancialYear { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid ItOtherSourcesOfIncomeHeadId { get; set; }
        [ForeignKey(nameof(ItOtherSourcesOfIncomeHeadId))]
        public ItOtherSourcesOfIncomeHead ItOtherSourcesOfIncomeHead { get; set; }
        public decimal DOtheSourcesOfIncomeDeclaredAmount { get; set; }
        public decimal? DOtheSourcesOfIncomeActualAmount { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual ItOtherSourcesOfIncomeHead GuidItOtherSourcesOfIncomeHead { get; set; } = null!;
        //public virtual UtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
