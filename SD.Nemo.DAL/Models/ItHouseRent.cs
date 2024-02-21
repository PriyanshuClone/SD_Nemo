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
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItHouseRentId")]
        public Guid Id { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string RentalPeriodFrom { get; set; }
        public string RentalPeriodTo { get; set; }
        public decimal DeclaredRentPerMonth { get; set; }
        public decimal ActualRentPaid { get; set; }
        public string Address { get; set; } = null!;
        public string LandlordName { get; set; } = null!;
        public string LandlordPan { get; set; } = null!;
        public bool MetroOrNonMetroCity { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
