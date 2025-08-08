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
    public class Gratuity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("GratuityId")]
        public Guid GratuityId { get; set; }

        public string ServicePeriod { get; set; }

        public decimal LastSalary { get; set; }

        public decimal? FinalAmount { get; set; }

        public string Status { get; set; }

        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid? GratuityRuleId { get; set; }

        [ForeignKey(nameof(GratuityRuleId))]
        public GratuityRule? GratuityRule { get; set; }

    }
}
