using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeDetailTDSResponseDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public string DepartmentName { get; set; }
        public decimal? MonthlySalary { get; set; }
        public decimal? AnnualSalary { get; set; }
        public decimal? ActualEarning { get; set; }
        public string PanNumber { get; set; }
        public Guid FinancialYearID { get; set; }

        public Guid? CompanyBranchId { get; set; }

    }
}
