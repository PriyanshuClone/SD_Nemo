using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace SD.Nemo.DAL.Models
{
    [Index(nameof(PayHeadGroupId), nameof(CompanyBranchId), IsUnique = true)]
    public class PayHeadGroupMapping : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadGroupMappingId")]
        public Guid PayHeadGroupMappingId { get; set; }

        [Required]
       
        public Guid PayHeadGroupId { get; set; }

        [ForeignKey(nameof(PayHeadGroupId))]

        [JsonIgnore]
        public PayHeadGroup PayHeadGroup { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch companyBranch { get; set; }

        public int Status { get; set; }
        
    }
}

