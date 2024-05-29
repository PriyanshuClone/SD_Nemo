using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class PayHeadTemplateDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("PayHeadTemplateDetailsId")]

        public Guid PayHeadTemplateDetailsId { get; set; }

        public Guid PayHeadTemplateId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateId))]
        public PayHeadTemplate PayHeadTemplate { get; set; }

        public Guid PayHeadTemplateMappingId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateMappingId))]
        public PayHeadTemplateMapping PayHeadTemplateMapping { get; set; }

        //public Guid PayHeadIdToCalculatePercentOn { get; set; }
        public Guid PayHeadCalculationId { get; set; }

        [ForeignKey(nameof(PayHeadCalculationId))]
        public PayHeadCalculation PayHeadCalculation { get; set; }

        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; }
        public decimal PayHeadValue { get; set; }
        //public Guid CustomFormulaId { get; set; }
        public Guid CustomFormulaId { get; set; }

        [ForeignKey(nameof(CustomFormulaId))]
        public CustomFormula CustomFormula { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }
    }
}
