using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class PFAndESIReport
    {
        public Guid SalaryId { get; set; }
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? PayCode { get; set; }
        public string? EmployeeName { get; set; }
        public decimal? TotalDaysPayable { get; set; }

        public string? BranchName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? PF { get; set; }
        public string? UAN { get; set; }
        public string? ESI { get; set; }
        public string? PAN { get; set; }
        public string? SalaryMonth { get; set; }
        public string? SalaryYear { get; set; }
        public decimal? MonthlySalaryAmount { get; set; }

        public decimal? Basic_Amount { get; set; }
        public decimal? NCP_Days { get; set; }

        public decimal? EPF_Wages { get; set; }

        public decimal? PF_EE_Amount { get; set; }

        public decimal? PF_ER_Amount { get; set; }

        public decimal? EPS_Amount { get; set; }
        public decimal? PF_Admin { get; set; }

        public string? CompanyPfNo { get; set; }
        public string? CompanyEsiNo { get; set; }
        public decimal? EDLI_Amount { get; set; }
        public decimal? VPF_Amount { get; set; }
        public decimal? TotalPFContribution { get; set; }
        public decimal? ESI_EE { get; set; }
        public decimal? ESI_ER { get; set; }

        public decimal? TotalESIContribution { get; set; }

    }
}
