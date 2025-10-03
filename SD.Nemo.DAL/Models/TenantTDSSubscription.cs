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
    public class TenantTDSSubscription : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("TenantTDSSubscriptionID")]
        public Guid TenantTDSSubscriptionID { get; set; }

        public string SchemaName { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public int APIHitCount { get; set; }

        public Guid BranchID { get; set; }
        [ForeignKey(nameof(BranchID))]
        public CompanyBranch CompanyBranch { get; set; }
    }
}
