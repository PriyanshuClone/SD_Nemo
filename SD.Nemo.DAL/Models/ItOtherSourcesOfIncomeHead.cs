using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD.Nemo.DAL.Models;

namespace SD_Nemo_API.Data
{
    public partial class ItOtherSourcesOfIncomeHead : BaseClass
    {
        //public ItOtherSourcesOfIncomeHead()
        //{
        //    TblItOtherSourcesOfIncomeAmounts = new HashSet<ItOtherSourcesOfIncomeAmount>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItOtherSourcesOfIncomeHeadId")]
        public Guid Id { get; set; }
        public string OtherSourcesOfIncomeHeadName { get; set; } = null!;

        //public virtual ICollection<ItOtherSourcesOfIncomeAmount> TblItOtherSourcesOfIncomeAmounts { get; set; }
    }
}
