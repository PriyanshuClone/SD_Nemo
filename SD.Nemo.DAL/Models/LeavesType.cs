using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class LeavesType : BaseClass
    {
        //public TblLeavesType()
        //{
        //    TblLeavesPolicies = new HashSet<TblLeavesPolicy>();
        //}

        [Key]
        public Guid GuidLeavesTypeId { get; set; }
        public string TLeaveTypeName { get; set; } = null!;
        public string TLeaveDisplayname { get; set; } = null!;

        //public virtual ICollection<TblLeavesPolicy> TblLeavesPolicies { get; set; }
    }
}
