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
    public class BranchAddressDetailDto
    {
        public Guid Id { get; set; }

        [Required]
      

        public Guid? CountryId { get; set; }

        public Guid? StateId { get; set; }

        public Guid? CityId { get; set; }

        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }

        public Guid CompanyBranchId { get; set; }

        
        public int Status { get; set; }

    }
}
