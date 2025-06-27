using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyRequestDto
    {
        public Guid CompanyId { get; set; }

        [Required]
        public string CompanyName { get; set; }
        public string CompanyCode { get; set; }

        public string Industry { get; set; }
        public string DateFormat { get; set; }

        public string? Companylogo { get; set; }

        public Guid CompanyGroupId { get; set; }

        public string DateFieldSeperator { get; set; }

        [MaxLength(10)]
        public string TimeFormat { get; set; }

        [MaxLength(20)]
        public string TimeDisplayFormat { get; set; }

        [MaxLength(100)]
        public string Timezone { get; set; }

        public bool AdjustForDST { get; set; }

        public DateTime? SalaryProcessDate { get; set; }
        public string? BiometricURL { get; set; }

        public int Status { get; set; }
        //public virtual ICollection<CompanyBrachRequestDto> CompanyBranchsDto { get; set; } = new List<CompanyBrachRequestDto>();


    }
}
