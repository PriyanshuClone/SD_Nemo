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
    public class EmployeeTDSSchedule : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeTDSScheduleID")]
        public Guid EmployeeTDSScheduleID { get; set; }
        public Guid EmployeeTDSHeaderID { get; set; }

        [ForeignKey(nameof(EmployeeTDSHeaderID))]
        public EmployeeTDSHeader EmployeeTDSHeader { get; set; }
        public DateTime MonthAndYear { get; set; }
        //public DateTime ToDate { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal? TaxDeduction { get; set; }
        public string TDSStatus { get; set; }
        public  string Revised { get; set; }

    }
}
