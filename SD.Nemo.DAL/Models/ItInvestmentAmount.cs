using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ItInvestmentAmount : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItInvestmentAmountId")]
        public Guid Id { get; set; }
        //public Guid ItInvestmentAmountId { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear UtilityFinancialYear { get; set; }
        public Guid? EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid ItInvestmentOptionsId { get; set; }
        [ForeignKey(nameof(ItInvestmentOptionsId))]
        public ItInvestmentOption ItInvestmentOption { get; set; }
        public decimal DeclaredInvestmentAmount { get; set; }
        public decimal? ActualInvestmentAmount { get; set; }
        public decimal DeclaredEligibleForDeduction { get; set; }
        public decimal? ActualEligibleForDeduction { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual ItInvestmentOption GuidItInvestmentOptions { get; set; } = null!;
        //public virtual UtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
