using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblItInvestmentSection
    {
        public TblItInvestmentSection()
        {
            TblItInvestmentOptions = new HashSet<TblItInvestmentOption>();
        }

        [Key]
        public Guid GuidItInvestmentSectionsId { get; set; }
        public string TInvestmentSectionName { get; set; } = null!;

        public virtual ICollection<TblItInvestmentOption> TblItInvestmentOptions { get; set; }
    }
}
