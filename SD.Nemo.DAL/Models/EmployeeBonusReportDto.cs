using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeBonusReportDto
    {
        public int SerialNo { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Branch { get; set; }
        public string Status { get; set; }
        public string Head { get; set; }
        public DateTime? DOJ { get; set; }
        public decimal? TotalWorkingDays { get; set; }
        public decimal? LeavesAvailed { get; set; }
        public decimal? BalanceLeaves { get; set; }
        public decimal? BasicSalary { get; set; }
        public decimal? TotalEarningFY { get; set; }
        public decimal? SalaryWithdrawnFY { get; set; }
        public decimal? Bonus { get; set; }
        public decimal? LE { get; set; }
        public decimal? Total { get; set; }
        public decimal? AdvanceAdjusted { get; set; }
        public decimal? AlreadyPaid { get; set; }
        public decimal? NetPayable { get; set; }
        public string TallyEntryRemark { get; set; }
        public string Remarks { get; set; }
        public int WorkingPeriodYears { get; set; }
    }
}
