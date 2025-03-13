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
    public class SalaryDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("SalaryDetailId")]
        public Guid SalaryDetailId { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal Amount { get; set; }

        public Guid SalaryID { get; set; }
        [ForeignKey(nameof(SalaryID))]
        public Salary Salary { get; set; }

        public Guid PayHeadId { get; set; }
        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public Guid EmployeeCtcDetailId { get; set; }
        [ForeignKey(nameof(EmployeeCtcDetailId))]
        public EmployeeCtcDetail EmployeeCtcDetail { get; set; }

       


    }
}
