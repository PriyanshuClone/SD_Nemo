//using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class LeavesPolicy : BaseClass
    {
        //public TblLeavesPolicy()
        //{
        //    TblEmployeeAllowedLeaves = new HashSet<TblEmployeeAllowedLeaf>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid LeavesPolicyId { get; set; }
        public Guid LeavesTypeId { get; set; }

        [ForeignKey(nameof(LeavesTypeId))]
        public LeavesType LeavesType { get; set; }
        public int NoOfLeavesAllowed { get; set; }
        public string Frequency { get; set; } = null!;

        //public virtual LeavesType GuidLeavesType { get; set; } = null!;
        //public virtual ICollection<TblEmployeeAllowedLeaf> TblEmployeeAllowedLeaves { get; set; }
    }
}