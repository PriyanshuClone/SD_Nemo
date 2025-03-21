using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AddressDetaillFieldResponseDto
    {
        public Guid Id { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? AddressType { get; set; }

        public Guid? CountryId { get; set; }

        public virtual Location Country { get; set; }

        public Guid? StateId { get; set; }

        public virtual Location State { get; set; }

        public Guid? CityId { get; set; }

        public virtual Location City { get; set; }

        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }

        public int Status { get; set; }

    }
}
