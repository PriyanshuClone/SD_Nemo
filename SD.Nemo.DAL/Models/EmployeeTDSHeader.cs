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
    public class EmployeeTDSHeader : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeTDSHeaderID")]
        public Guid EmployeeTDSHeaderID { get; set; }


        public Guid EmployeeID { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public EmployeeBasicDetail EmployeeBasicDetails { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal MonthlySalary { get; set; }
        public decimal AnnualSalary { get; set; }
        public decimal ActualAnnualEarning { get; set; }
        public decimal TaxableIncome { get; set; }
        public decimal TotalTax { get; set; }
        public decimal MonthlyTax { get; set; }
        public decimal BalanceTaxAmount { get; set; }
        public int Status { get; set; }
        public Guid UtilityFinancialYearId { get; set; }

        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear UtilityFinancialYear { get; set; }



        public virtual ICollection<EmployeeTDSSchedule> EmployeeTDSSchedules { get; set; }



    }
}
