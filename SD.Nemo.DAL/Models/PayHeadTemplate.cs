using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{


    [Index(nameof(PayHeadTemplateName), IsUnique = true)]
    public partial class PayHeadTemplate : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("PayHeadTemplateId")]

        public Guid PayHeadTemplateId { get; set; }
        public int? SerialNumber { get; set; }

        [Column("PayHeadTemplateName")]
        public string PayHeadTemplateName { get; set; } = null!;
        public string PayHeadTemplateDescription { get; set; }

        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }


         public virtual ICollection<PayHeadTemplateMapping> PayHeadTemplateMappings { get; set; }
        //public virtual ICollection<PayHeadTemplateDetail> PayHeadTemplateDetails { get; set; }


    }
}
