using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class ESICalculationMonthLimit : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ESICalculationMonthLimitID")]
        public Guid ESICalculationMonthLimitID { get; set; }
        public Guid BranchID { get; set; }

        [ForeignKey(nameof(BranchID))]
        public CompanyBranch CompanyBranchs { get; set; }
        public string FirstMonth { get; set; }
        public string SecondMonth  { get; set; }
        public int Status { get; set; }

    }
}
