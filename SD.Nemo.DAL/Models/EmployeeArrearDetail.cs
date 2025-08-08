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
    public class EmployeeArrearDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeArrearDetailId")]
        public Guid EmployeeArrearDetailId { get; set; }
        public Guid PayheadID { get; set; }

        [ForeignKey(nameof(PayheadID))]
        public PayHead PayHead { get; set; }

        public Guid EmployeeArrearId { get; set; }

        [ForeignKey(nameof(EmployeeArrearId))]
        public EmployeeArrear EmployeeArrear { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal CurrentCTCValue { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal PreviousCTCValue { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal CurrentValue { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal PreviousValue { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal DifferenceSalaryAmount { get; set; }
    }
}
