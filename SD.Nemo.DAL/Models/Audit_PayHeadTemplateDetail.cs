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
    public class Audit_PayHeadTemplateDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid PayHeadTemplateDetail_AuditId { get; set; }

        public Guid PayHeadTemplateDetailsId { get; set; }

        public Guid PayHeadTemplateId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateId))]
        public PayHeadTemplate PayHeadTemplate { get; set; }

        public Guid PayHeadTemplateMappingId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateMappingId))]
        public PayHeadTemplateMapping PayHeadTemplateMapping { get; set; }

        public Guid? PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public Guid? CustomFormulaId { get; set; }

        [ForeignKey(nameof(CustomFormulaId))]
        public CustomFormula CustomFormula { get; set; }
        public int Status { get; set; }

        public string ActionType { get; set; }

        public string? BeforeData { get; set; }

        public string? AfterData { get; set; }

        public string? ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }

    }
}
