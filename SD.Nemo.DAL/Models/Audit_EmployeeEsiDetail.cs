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
    public  class Audit_EmployeeEsiDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]       
        public Guid Audit_EmployeeEsiDetailID { get; set; }
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string EmployeeEsiEffectiveDate { get; set; }
        public bool IncludeEsiEmployerContributionInCtcOverruleCompanyValue { get; set; }

        public string ActionType { get; set; }

        public string? BeforeData { get; set; }

        public string? AfterData { get; set; }

        public string? ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }
    }
}
