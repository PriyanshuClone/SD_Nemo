using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyStatutoryIdentityDto
    {
        
        public Guid Id { get; set; }

        [Required]
        public Guid CompanyBranchId { get; set; }
        [Required]
        public string CompanyPanNo { get; set; } = null!;
        public string? CompanyCinNo { get; set; }
        public string? CompanyPfNo { get; set; }
        public string? CompanyEsiNo { get; set; }
        public string? CompanyTanNo { get; set; }
        public string? CompanyTdsCircle { get; set; }
        public string? CompanyAoCode { get; set; }
        public string? PfCalculation { get; set; }
        public string? PfOverridableEmployee { get; set; }

        public bool? isPfExpensesIncludeInCTC { get; set; }
        public bool? isPfExpensesOverridableAtEmployeeLevel { get; set; }

        public string? TradeNumber { get; set; }

        public string? EIDNumber { get; set; }
        public int Status { get; set; }
    }
}
