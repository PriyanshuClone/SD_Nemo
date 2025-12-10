using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class SalaryFreezing : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("SalaryFreezingID")]
        public Guid SalaryFreezingID { get; set; }

        public DateTime? SalaryMonthAndYear { get; set; }
        public string SalaryYear { get; set; }
        public DateTime? PayRunDate { get; set; }

        public int TotalEmployees { get; set; }
        public decimal? TotalCTC { get; set; }
        public decimal? TotalCalculatedCTC { get; set; }

        public DateTime? FreezeDate { get; set; }

        [Required]
        public Guid CompanyBranchId { get; set; }
        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public Guid CompanyId { get; set; }
        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }

        public bool FeozenStatus { get; set; }


    }
}
