using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblItPreviousEmployment
    {
        [Key]
        public Guid GuidItPreviousEmploymentId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public decimal DIncomeAfterExemptions { get; set; }
        public decimal DIncomeTaxAmount { get; set; }
        public decimal DProfessionalTaxAmount { get; set; }
        public decimal DEmployeePfamount { get; set; }
        public decimal DLeaveEncashmentAmountExemptions { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
