using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Hist_Employeectc:BaseClass
    {
        [Key]
        public Guid EmployeeCtcId { get; set; }
        public int? SerialNumber { get; set; }

        public Guid? PayHeadTemplateId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateId))]
        public PayHeadTemplate PayHeadTemplate { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public DateTime EffectiveDate { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal? CtcAmount { get; set; }
        public decimal? MonthlyCtcAmount { get; set; }

        public int Status { get; set; }

        public DateTime ArchivedOn { get; set; } = DateTime.UtcNow;


        [NotMapped]
        public string TableName { get; set; }
    }
}
