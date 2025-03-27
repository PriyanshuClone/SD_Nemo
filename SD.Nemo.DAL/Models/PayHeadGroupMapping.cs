using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class PayHeadGroupMapping: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadGroupMappingId")]
        public Guid PayHeadGroupMappingId { get; set; }

        [Required]
       
        public Guid PayHeadGroupId { get; set; }

        [ForeignKey(nameof(PayHeadGroupId))]
        public PayHeadGroup PayHeadGroup { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch companyBranch { get; set; }

        public int Status { get; set; }
        
    }
}

