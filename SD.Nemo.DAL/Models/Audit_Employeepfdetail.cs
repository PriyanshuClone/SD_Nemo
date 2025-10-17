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
    public class Audit_Employeepfdetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public Guid Audit_EmployeepfdetailID { get; set; }
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public bool EmployeePfApplicable { get; set; }
        public string? EmployeePfEffectiveDate { get; set; }
        public bool? IncludeEdliInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfAdminChargesInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfEmployerContributionInCtcOverruleCompanyValue { get; set; }
        public string? PfCalculationOn { get; set; }
        public string? PfOverridableEmployee { get; set; }
        public string? EmployerContributionCalculate { get; set; }
        public string? EmployeeContributionCalculate { get; set; }

        public int Status { get; set; }

        public string ActionType { get; set; }

        public string? BeforeData { get; set; }

        public string? AfterData { get; set; }


        public string? ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }
    }
}
