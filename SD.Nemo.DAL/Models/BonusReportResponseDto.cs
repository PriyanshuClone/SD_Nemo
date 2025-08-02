using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class BonusReportResponseDto
    {


        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public decimal TotalPaidSalary { get; set; }
        public decimal TotalBonusAmount { get; set; }




    }
}
