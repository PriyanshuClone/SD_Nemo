using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeArrear : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeArrearId")]
        public Guid EmployeeArrearId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public Guid ArrearMasterId { get; set; }

        [ForeignKey(nameof(ArrearMasterId))]
        public ArrearMaster ArrearMaster { get; set; }


        public Guid? UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear? UtilityFinancialYear { get; set; }

        public Guid? PreviousPayHeadTemplateId { get; set; }

        [ForeignKey(nameof(PreviousPayHeadTemplateId))]
        public virtual PayHeadTemplate PreviousPayHeadTemplate { get; set; }

        public Guid? CurrentPayHeadTemplateId { get; set; }

        [ForeignKey(nameof(CurrentPayHeadTemplateId))]
        public virtual PayHeadTemplate CurrentPayHeadTemplate { get; set; }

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

        [ForeignKey(nameof(CurrentEmployeeCtcId))]
        public EmployeeCtc CurrentEmployeeCtc { get; set; }

        public Guid PreviousEmployeeCtcId { get; set; }

        [ForeignKey(nameof(PreviousEmployeeCtcId))]
        public EmployeeCtc PreviousEmployeeCtc { get; set; }

        public Guid EmployeeAttendanceId { get; set; }
        [ForeignKey(nameof(EmployeeAttendanceId))]
        public EmployeeAttendance EmployeeAttendance { get; set; }

        public int Status { get; set; }
        public ICollection<EmployeeArrearDetail> EmployeeArrearDetails { get; set; }
    }
}
