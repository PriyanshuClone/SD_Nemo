using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblItInvestmentOption
    {
        public TblItInvestmentOption()
        {
            TblItInvestmentAmounts = new HashSet<TblItInvestmentAmount>();
        }

        [Key]
        public Guid GuidItInvestmentOptionsId { get; set; }
        public Guid GuidItInvestmentSectionsId { get; set; }
        public string TInvestmentName { get; set; } = null!;

        public virtual TblItInvestmentSection GuidItInvestmentSections { get; set; } = null!;
        public virtual ICollection<TblItInvestmentAmount> TblItInvestmentAmounts { get; set; }
    }
}
