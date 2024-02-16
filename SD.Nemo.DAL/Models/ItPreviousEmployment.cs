using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ItPreviousEmployment : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItPreviousEmploymentId")]
        public Guid Id { get; set; }

        public Guid UtilityFinancialYearId { get; set; }

        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear UtilityFinancialYear { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public decimal IncomeAfterExemptions { get; set; }
        public decimal IncomeTaxAmount { get; set; }
        public decimal ProfessionalTaxAmount { get; set; }
        public decimal EmployeePfamount { get; set; }
        public decimal LeaveEncashmentAmountExemptions { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual UtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
