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
    public class Hist_EmployeeCtcDetail: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid EmployeeCtcDetailId { get; set; }
        public Guid EmployeeCtcId { get; set; }

        [ForeignKey(nameof(EmployeeCtcId))]
        public EmployeeCtc EmployeeCtc { get; set; }
        public Guid PayHeadId { get; set; }
        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal Value { get; set; }
        public int Status { get; set; }
        public DateTime ArchivedOn { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public string TableName { get; set; }

    }
}
