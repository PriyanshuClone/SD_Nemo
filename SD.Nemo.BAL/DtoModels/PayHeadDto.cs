using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadDto
    {
        public Guid PayHeadId { get; set; }
        public int? SerialNumber { get; set; }

        public string PayHeadName { get; set; } = null!;
        public string? PayHeadDisplayName { get; set; }
        public string PayHeadType { get; set; } = null!;
        public string PayHeadFrequency { get; set; } = null!;
        public string? EligibilityMaxSalaryLimit { get; set; }
        public string? EligibilityMinSalaryLimit { get; set; }
        public string? MinSalaryAmt { get; set; }
        public string? MaxSalaryAmt { get; set; }
        public string? PayHeadMaxAmount { get; set; }
        public string? IsIncludeInCTC { get; set; }
        public string? IsOverrideAtCompanyLevel { get; set; }
        public string PayHeadMaxSalaryAmountAsPerCompany { get; set; } = null!;

        public string? IncludeInSalarySlip { get; set; }

        public string? IsOverrideAtEmployeeLevel { get; set; }
        public string? PayHeadMaxSalaryAmountEmployee { get; set; }

        public string? DisbursementFrequency { get; set; }

        public int? MonthsToSpread { get; set; }
        public string? StartMonthOfDisbursement { get; set; }

        public Guid PayHeadGroupId { get; set; }

        public int Status { get; set; }

        public IEnumerable<PayHeadDetailDto>? PayHeadDetailDto { get; set; }

    }
}
