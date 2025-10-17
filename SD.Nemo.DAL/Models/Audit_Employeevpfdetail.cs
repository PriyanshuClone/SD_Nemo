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
    public class Audit_Employeevpfdetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public Guid Employeevpfdetailid { get; set; }
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string EmployeeVpfEffectiveDate { get; set; }
        public string EmployeeVpfFixedOrPercent { get; set; } = null!;
        public decimal? EmployeeVpfAmount { get; set; }
        public decimal? EmployeeVpfPercent { get; set; }

        public string ActionType { get; set; }

        public string? BeforeData { get; set; }

        public string? AfterData { get; set; }


        public string? ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }
    }
}
