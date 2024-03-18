using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyBrachRequestDto
    {
        public Guid Id { get; set; }
        public Guid? AddressId { get; set; }

        [Required]
        public string CompanyBranchName { get; set; }
        public string BranchCurrency { get; set; }

        public int Status { get; set; }
        public Guid? CompanyId { get; set; }

        //public Company Company { get; set; }
        //public virtual ICollection<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailsDto { get; set; } = new HashSet<CompanyBranchContactRequestDetailDto>();

    }
}
