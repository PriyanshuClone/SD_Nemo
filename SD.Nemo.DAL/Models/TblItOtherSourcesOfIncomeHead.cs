

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblItOtherSourcesOfIncomeHead
    {
        //public TblItOtherSourcesOfIncomeHead()
        //{
        //    TblItOtherSourcesOfIncomeAmounts = new HashSet<TblItOtherSourcesOfIncomeAmount>();
        //}

        [Key]
        public Guid GuidItOtherSourcesOfIncomeHeadId { get; set; }
        public string TOtherSourcesOfIncomeHeadName { get; set; } = null!;

        //public virtual ICollection<TblItOtherSourcesOfIncomeAmount> TblItOtherSourcesOfIncomeAmounts { get; set; }
    }
}
