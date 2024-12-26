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
    public class BranchAddressDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BranchAddressDetailId")]
        public Guid BranchAddressDetailId { get; set; }

        [Required]
        public string? CountryName { get; set; }
      
        public string? State { get; set; }
        public string? City { get; set; }
        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public virtual CompanyBranch CompanyBranch { get; set; }
        public int Status { get; set; }


    }
}
