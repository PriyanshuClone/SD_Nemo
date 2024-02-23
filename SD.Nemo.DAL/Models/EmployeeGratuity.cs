using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;
using SD.Nemo.DAL.Repositories;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeGratuity : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeGratuityId")]
        public Guid Id { get; set; }

        [Required]
        public decimal gratuityLimit { get; set; }
        public decimal gratuityAmount { get; set; }
        public decimal EmployerMaxGratuityAmount { get; set; }
        public int yearsServed { get; set; }
        public int monthsServed { get; set; }
        //public decimal gratuityAmount { get; set; }
        public bool OverrideMaxGratutityAmount { get; set; }
        public int Status { get; set; }


        //public decimal EmployerMaxGratuityAmount { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid GratuituRuleId { get; set; }

        [ForeignKey(nameof(GratuituRuleId))]
        public GratuityRule GratuityRule { get; set; }

    }
}
