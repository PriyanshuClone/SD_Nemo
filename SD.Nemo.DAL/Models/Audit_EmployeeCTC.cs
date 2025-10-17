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
    public class Audit_EmployeeCTC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid AuditId { get; set; }

        [Required]
        public Guid EmployeeCtcId { get; set; }

        public int? SerialNumber { get; set; }

        public Guid? PayHeadTemplateId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateId))]
        public PayHeadTemplate? PayHeadTemplate { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        [Required]
        public DateTime EffectiveDate { get; set; }

        public decimal? CtcAmount { get; set; }

        public decimal? MonthlyCtcAmount { get; set; }

        [Required]
        public int Status { get; set; }


        public string ActionType { get; set; }

        public string? BeforeData { get; set; }
        public string? AfterData { get; set; }

        [StringLength(200)]
        public string? ChangedBy { get; set; }

        [Required]
        public DateTime ChangedDate { get; set; }


    }
}
