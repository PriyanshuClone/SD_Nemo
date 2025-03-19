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
        public string? EmployeeName { get; set; }
        public string? BranchName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? PF { get; set; }
        public string? UAN { get; set; }
        public string? ESI { get; set; }
        public string? PAN { get; set; }
        public string? SalaryMonth { get; set; }
        public string? SalaryYear { get; set; }
        public string? Basic_Amount { get; set; }

        public string? PF_EE_Amount { get; set; }

        public string? PF_ER_Amount { get; set; }

        public string? EPS_Amount { get; set; }
        public string? PF_Admin { get; set; }

        public string? EDLI_Amount { get; set; }
        public string? VPF_Amount { get; set; }
        public string? TotalPFContribution { get; set; }
        public string? ESI_EE { get; set; }
        public string? ESI_ER { get; set; }
        public string? TotalESIContribution { get; set; }




    }
}
