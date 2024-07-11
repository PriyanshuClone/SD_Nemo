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
    public class SalaryLoanRecovery : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("SalaryLoanRecoveryId")]
        public Guid SalaryLoanRecoveryId { get; set; }

        public Guid SalaryID { get; set; }
        [ForeignKey(nameof(SalaryID))]
        public Salary Salary { get; set; }

        public Guid EmployeeLoanRecoveryId { get; set; }
        [ForeignKey(nameof(EmployeeLoanRecoveryId))]
        public EmployeeLoanRecovery EmployeeLoanRecovery { get; set; }
    }
}
