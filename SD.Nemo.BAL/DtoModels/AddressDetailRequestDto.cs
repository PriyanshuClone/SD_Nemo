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
    public class AddressDetailRequestDto
    {
        public Guid Id { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }
        public string? AddressType { get; set; }

        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }

        public Guid? CountryId { get; set; }

        public Guid? StateId { get; set; }

        public Guid? CityId { get; set; }

        public int Status { get; set; }

        // Optional location names to resolve Country/State/City when IDs are not provided.
        public List<LocationStoreDto>? LocationStoreDtos { get; set; }
    }

    public class AddressDetailBulkDto
    {
        public List<AddressDetailRequestDto> AddressDetails { get; set; } = new();
    }

}
