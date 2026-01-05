using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Salary : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("SalaryID")]
        public Guid SalaryID { get; set; }

        public Guid? EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid? UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear? UtilityFinancialYear { get; set; }

        [Required]
        [MaxLength(50)]
        public string Month { get; set; }
        [MaxLength(50)]
        public string? SalaryYear { get; set; }
        public decimal? MonthlySalaryAmount { get; set; }
        public decimal? MonthlySalaryDeduction { get; set; }
        public decimal? MonthlySalaryNetAmount { get; set; }

        public decimal? TotalSalary { get; set; }

        public Guid BranchId { get; set; }
        [ForeignKey(nameof(BranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public Guid EmployeeAttendanceId { get; set; }
        [ForeignKey(nameof(EmployeeAttendanceId))]
        public EmployeeAttendance EmployeeAttendance { get; set; }
        public Guid? EmployeeBankDetailId { get; set; }
        [ForeignKey(nameof(EmployeeBankDetailId))]
        public EmployeeBankDetail? EmployeeBankDetail { get; set; }

        public Guid? MinimumWagesCategoryId { get; set; }

        [ForeignKey(nameof(MinimumWagesCategoryId))]
        public MinimumWagesCategory? MinimumWagesCategory { get; set; }


        public virtual ICollection<SalaryDetail> SalaryDetails { get; set; }
        public virtual ICollection<SalaryLoanRecovery> SalaryLoanRecoveries { get; set; }



    }
}