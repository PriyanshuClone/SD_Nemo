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
    public class Audit_EmployeeCtcDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid AuditId { get; set; }

        public Guid EmployeeCtcDetailId { get; set; }
        public Guid EmployeeCtcId { get; set; }

        [ForeignKey(nameof(EmployeeCtcId))]
        public EmployeeCtc EmployeeCtc { get; set; }
        public Guid PayHeadId { get; set; }
        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }


        public decimal Value { get; set; }
        public int Status { get; set; }

        public string ActionType { get; set; }

        public string? BeforeData { get; set; }
        public string? AfterData { get; set; }

        public string? ChangedBy { get; set; }

        [Required]
        public DateTime ChangedDate { get; set; }

    }
}
