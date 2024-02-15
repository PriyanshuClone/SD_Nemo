using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ItInvestmentOption : BaseClass
    {
        //public ItInvestmentOption()
        //{
        //    TblItInvestmentAmounts = new HashSet<ItInvestmentAmount>();
        //}
         
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItInvestmentOptionsId")]
        public Guid Id { get; set; }
        //public Guid ItInvestmentOptionsId { get; set; }
        public Guid ItInvestmentSectionsId { get; set; }

        [ForeignKey(nameof(ItInvestmentSectionsId))]
        public ItInvestmentSection ItInvestmentSection { get; set; }
        public string TInvestmentName { get; set; } = null!;

        //public virtual ItInvestmentSection GuidItInvestmentSections { get; set; } = null!;
        //public virtual ICollection<ItInvestmentAmount> TblItInvestmentAmounts { get; set; }
    }
}
