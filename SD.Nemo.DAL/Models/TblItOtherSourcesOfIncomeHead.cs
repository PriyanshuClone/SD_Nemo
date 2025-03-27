using System.ComponentModel.DataAnnotations;
using SD.Nemo.DAL.Models;

namespace SD_Nemo_API.Data
{
    public partial class TblItOtherSourcesOfIncomeHead: BaseClass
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
