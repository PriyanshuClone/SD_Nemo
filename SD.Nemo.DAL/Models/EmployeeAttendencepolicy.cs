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
    public class EmployeeAttendencepolicy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeePolicyId")]
        public Guid EmployeePolicyId { get; set; }

        public Guid?  EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail? Employee { get; set; }

        public int Month { get; set; } 
        public int Year { get; set; }

        public int LateIn { get; set; }
        public int EarlyOut { get; set; }
        public int HalfDays { get; set; }
        public int Leaves { get; set; }

        public int SalaryDeductionDays  { get; set; }

    }
}
