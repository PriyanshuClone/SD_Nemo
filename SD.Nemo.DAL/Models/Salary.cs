using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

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

        [Required]
        public string Month { get; set; }
        public string? SalaryYear { get; set; }

        public Guid BranchId { get; set; }
        [ForeignKey(nameof(BranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public Guid EmployeeAttendanceId { get; set; }
        [ForeignKey(nameof(EmployeeAttendanceId))]
        public EmployeeAttendance EmployeeAttendance { get; set; }
        public Guid EmployeeBankDetailId { get; set; }
        [ForeignKey(nameof(EmployeeBankDetailId))]
        public EmployeeBankDetail EmployeeBankDetail { get; set; }

        public virtual ICollection<SalaryDetail> SalaryDetails { get; set; }
        public virtual ICollection<SalaryLoanRecovery> SalaryLoanRecoveries { get; set; }






    }
}
