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
        public Guid Id { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }
        public string RentalPeriodFrom { get; set; }
        public string RentalPeriodTo { get; set; }
        public decimal DeclaredRentPerMonth { get; set; }
        public decimal ActualRentPaid { get; set; }
        public string Address { get; set; } = null!;
        public string LandlordName { get; set; } = null!;
        public string LandlordPan { get; set; } = null!;
        public bool MetroOrNonMetroCity { get; set; }
    }
}
