using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeArrearResponseDto
    {
        public Guid EmployeeArrearId { get; set; }
        public Guid EmployeeId { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid CompanyBranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }

        public Guid ArrearMasterId { get; set; }

        public Guid? UtilityFinancialYearId { get; set; }

        public Guid? PreviousPayHeadTemplateId { get; set; }

        public Guid? CurrentPayHeadTemplateId { get; set; }

        public DateTime PreviousEffectiveDate { get; set; }
        public DateTime CurrentEffectiveDate { get; set; }
        public DateTime MonthYearOFArrear { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal? PreviousCtcAmount { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal? CurrentCtcAmount { get; set; }
        public decimal? PreviousMonthlyCtcAmount { get; set; }
        public decimal? CurrentMonthlyCtcAmount { get; set; }

        public decimal? PreviousMonthlySalaryAmount { get; set; }
        public decimal? PreviousMonthlySalaryDeduction { get; set; }
        public decimal? PreviousMonthlySalaryNetAmount { get; set; }

        public decimal? MonthlySalaryAmount { get; set; }
        public decimal? MonthlySalaryDeduction { get; set; }
        public decimal? MonthlySalaryNetAmount { get; set; }
        public decimal? DifferenceMonthlySalaryNetAmount { get; set; }

        public Guid CurrentEmployeeCtcId { get; set; }

        public Guid PreviousEmployeeCtcId { get; set; }

        public Guid EmployeeAttendanceId { get; set; }

        public int Status { get; set; }

        public List<EmployeeArrearDetailResponseDto> EmployeeArrearDetails { get; set; }
    }
}
