using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeTDSScheduleDto
    {
        public Guid EmployeeTDSScheduleID { get; set; }
        public Guid EmployeeTDSHeaderID { get; set; }
        public DateTime MonthAndYear { get; set; }
        //public DateTime ToDate { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal? TaxDeduction { get; set; }
        public string TDSStatus { get; set; }
        public string Revised { get; set; }
    }
}
