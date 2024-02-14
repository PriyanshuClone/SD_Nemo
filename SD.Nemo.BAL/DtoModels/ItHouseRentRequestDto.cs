using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ItHouseRentRequestDto
    {
        public Guid GuidItHouseRentId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime DtRentalPeriodFrom { get; set; }
        public DateTime? DRentalPeriodTo { get; set; }
        public decimal DDeclaredRentPerMonth { get; set; }
        public decimal? DActualRentPaid { get; set; }
        public string TAddress { get; set; } = null!;
        public string TLandlordName { get; set; } = null!;
        public string TLandlordPan { get; set; } = null!;
        public bool BMetroOrNonMetroCity { get; set; }
    }
}
