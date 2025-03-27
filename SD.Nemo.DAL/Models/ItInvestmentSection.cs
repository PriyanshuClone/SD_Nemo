using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD.Nemo.DAL.Models;

namespace SD_Nemo_API.Data
{
    public partial class ItInvestmentSection : BaseClass
    {
        //public ItInvestmentSection()
        //{
        //    TblItInvestmentOptions = new HashSet<ItInvestmentOption>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItInvestmentSectionsId")]
        public Guid Id { get; set; }
        public string InvestmentSectionName { get; set; } = null!;

        //public virtual ICollection<ItInvestmentOption> TblItInvestmentOptions { get; set; }
    }
}
