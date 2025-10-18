using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Audit_PayHeadTemplate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid PayHeadTemplate_AuditId { get; set; }

        public Guid PayHeadTemplateId { get; set; }

        public int? SerialNumber { get; set; }


        public string PayHeadTemplateName { get; set; } = null!;

        public string? PayHeadTemplateDescription { get; set; }

        public int Status { get; set; }


        public string ActionType { get; set; }

        public string? BeforeData { get; set; }

        public string? AfterData { get; set; }


        public string? ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }
    }
}
