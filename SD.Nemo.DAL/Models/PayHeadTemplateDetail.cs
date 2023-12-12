using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class PayHeadTemplateDetail
    {
        [Key]
        public Guid GuidPayHeadTemplateDetailsId { get; set; }
        public Guid GuidPayHeadTemplateId { get; set; }
        public Guid GuidPayHeadId { get; set; }
        public int NStatus { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual TblPayHead GuidPayHead { get; set; } = null!;
        //public virtual PayHeadTemplate GuidPayHeadTemplate { get; set; } = null!;
    }
}
