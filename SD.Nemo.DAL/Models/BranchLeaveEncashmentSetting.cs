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
    public class BranchLeaveEncashmentSetting
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BranchLeaveId")]
        public Guid BranchLeaveId { get; set; }

        public Guid? CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public virtual CompanyBranch? CompanyBranch { get; set; }

        public int? MaxEncashmentDays { get; set; }
        public int? MinLeaveBalance { get; set; }
        public decimal? TaxExemptionLimit { get; set; }
        public decimal? TDSRate { get; set; }

        [MaxLength(500)]
        public string? Remark { get; set; }

        public string? Status { get; set; }
    }
}

