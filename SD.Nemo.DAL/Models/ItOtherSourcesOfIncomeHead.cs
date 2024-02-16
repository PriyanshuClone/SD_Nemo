using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        //public Guid ItOtherSourcesOfIncomeHeadId { get; set; }
        public string OtherSourcesOfIncomeHeadName { get; set; } = null!;

        //public virtual ICollection<ItOtherSourcesOfIncomeAmount> TblItOtherSourcesOfIncomeAmounts { get; set; }
    }
}
