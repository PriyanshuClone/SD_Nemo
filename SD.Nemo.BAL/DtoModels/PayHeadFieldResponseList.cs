using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadFieldResponseList
    {
        //grouping
        public string PayHeadGroupName { get; set; }
        public int? SerialNumber { get; set; }

        //end
        public Guid PayHeadId { get; set; }
        public string PayHeadName { get; set; } = null!;
        public string? PayHeadDisplayName { get; set; }
        public string PayHeadFrequency { get; set; } = null!;


        public string PayHeadType { get; set; } = null!;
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

        public Guid? CompanyBranchId { get; set; }
        public string? BranchName { get; set; }

        public Guid PayHeadGroupId { get; set; }

        [ForeignKey(nameof(PayHeadGroupId))]
        public PayHeadGroup PayHeadGroup { get; set; }
        public int Status { get; set; }

        public ICollection<PayHeadDetailFieldDto> payHeadDetailFieldDtos { get; set; }


    }
}
