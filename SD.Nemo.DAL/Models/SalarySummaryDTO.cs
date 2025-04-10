using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    //public class SalarySummaryDTO
    //{
    //    public Guid? EmployeeId { get; set; }
    //    public string EmployeeFirstName { get; set; } = null!;
    //    public string? EmployeeLastName { get; set; }
    //    public string Month { get; set; }
    //    public string SalaryYear { get; set; }
    //}

    public class SalarySummaryDTO
    {
        public Guid? EmployeeId { get; set; }
        public string EmployeeFirstName { get; set; }
        public string EmployeeLastName { get; set; }
        public List<MonthYearDTO> Salaries { get; set; }
    }

    public class MonthYearDTO
    {
        public string Month { get; set; }
        public string SalaryYear { get; set; }
    }

}
