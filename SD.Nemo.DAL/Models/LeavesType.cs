using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class LeavesType : BaseClass
    {
        //public TblLeavesType()
        //{
        //    TblLeavesPolicies = new HashSet<TblLeavesPolicy>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid LeavesTypeId { get; set; }
        public string LeaveTypeName { get; set; } = null!;
        public string LeaveDisplayname { get; set; } = null!;

        //public virtual ICollection<TblLeavesPolicy> TblLeavesPolicies { get; set; }
    }
}