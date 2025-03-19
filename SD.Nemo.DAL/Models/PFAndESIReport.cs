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
        public string? CompanyBranchName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? EmployeePfno { get; set; }
        public string? EmployeeUanno { get; set; }
        public string? EmployeeEsino { get; set; }
        public string? EmployeePanno { get; set; }
        public string? SalaryMonth { get; set; }
        public string? SalaryYear { get; set; }
        public string? BasicAmount { get; set; }

        public string? EmployeePF { get; set; }

        public string? EmployeerPF { get; set; }

        public string? EPS { get; set; }
        public string? PFAdmin { get; set; }

        public string? EDLI { get; set; }
        public string? VPF { get; set; }
        public string? TotalPFContribution { get; set; }
        public string? EmployeeESI { get; set; }
        public string? EmployeerESI { get; set; }
        public string? TotalESIContribution { get; set; }




    }
}
