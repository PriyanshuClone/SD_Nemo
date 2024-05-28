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

        [Required]
        public string Month { get; set; }
       
        public Guid BranchId { get; set; }
        [ForeignKey(nameof(BranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public Guid EmployeeAttendanceId { get; set; }
        [ForeignKey(nameof(EmployeeAttendanceId))]
        public EmployeeAttendance EmployeeAttendance { get; set; }

        public Guid PayHeadId { get; set; }
        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public Guid EmployeeCtcDetailId { get; set; }
        [ForeignKey(nameof(EmployeeCtcDetailId))]
        public EmployeeCtcDetail EmployeeCtcDetail { get; set; }

        public Guid EmployeeLoanRecoveryId { get; set; }
        [ForeignKey(nameof(EmployeeLoanRecoveryId))]
        public EmployeeLoanRecovery EmployeeLoanRecovery { get; set; }

        public decimal Amount { get; set; }


    }
}
