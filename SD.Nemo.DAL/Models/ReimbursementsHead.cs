using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ReimbursementsHead : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ReimbursementsHeadId")]
        public Guid Id { get; set; }
        public string ReimbursementHeadName { get; set; } = null!;
        public string ReimbursementDisplayName { get; set; }
        public decimal MaximumReimbursableAmount { get; set; }
        public int Status { get; set; }
        //public string RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public string RecordUpdatedOn { get; set; }
        //public Guid RecordUpdatedBy { get; set; }
    }
}
