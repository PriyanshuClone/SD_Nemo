<<<<<<< HEAD
﻿

=======
﻿using SD.Nemo.DAL.Models;
>>>>>>> 18916bf4d67b6bbcbac0ac34eba8ff1a953348cd
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeCtc : BaseClass
    {
        //public TblEmployeeCtc()
        //{
        //    TblEmployeeCtcDetails = new HashSet<EmployeeCtcDetail>();
        //}

        [Key]
        public Guid EmployeeCtcId { get; set; }
        public Guid? PayHeadTemplateId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal? CtcAmount { get; set; }
        public int Status { get; set; }
    //    public DateTime DtRecordInsertedOn { get; set; }
    //    public Guid GuidRecordInsertedBy { get; set; }
    //    public DateTime? DtRecordUpdatedOn { get; set; }
    //    public Guid? GuidRecordUpdatedBy { get; set; }

    //    public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
    //    public virtual PayHeadTemplate? GuidPayHeadTemplate { get; set; }
    //    public virtual ICollection<EmployeeCtcDetail> TblEmployeeCtcDetails { get; set; }
    }
}
