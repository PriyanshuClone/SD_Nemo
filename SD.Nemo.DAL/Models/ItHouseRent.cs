using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ItHouseRent : BaseClass
    {
        [Key]
        public Guid GuidItHouseRentId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public DateTime DtRentalPeriodFrom { get; set; }
        public DateTime? DRentalPeriodTo { get; set; }
        public decimal DDeclaredRentPerMonth { get; set; }
        public decimal? DActualRentPaid { get; set; }
        public string TAddress { get; set; } = null!;
        public string TLandlordName { get; set; } = null!;
        public string TLandlordPan { get; set; } = null!;
        public bool BMetroOrNonMetroCity { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
