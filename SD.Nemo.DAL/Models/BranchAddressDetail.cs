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
    public class BranchAddressDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BranchAddressDetailId")]
        public Guid Id { get; set; }

        [Required]
      

        public Guid? CountryId { get; set; }

        [ForeignKey(nameof(CountryId))]
        public virtual Location Country { get; set; }

        public Guid? StateId { get; set; }

        [ForeignKey(nameof(StateId))]
        public virtual Location State { get; set; }

        public Guid? CityId { get; set; }

        [ForeignKey(nameof(CityId))]
        public virtual Location City { get; set; }

        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public virtual CompanyBranch CompanyBranch { get; set; }
        public int Status { get; set; }


    }
}
