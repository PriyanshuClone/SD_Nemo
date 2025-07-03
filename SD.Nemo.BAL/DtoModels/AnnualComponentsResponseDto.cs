using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AnnualComponentsResponseDto
    {
        public Guid AnnualComponentsId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid? UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear? UtilityFinancialYear { get; set; }

        public int? Month { get; set; }

        public decimal? Amount { get; set; }

        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public virtual CompanyBranch CompanyBranch { get; set; }

        public string? Statust { get; set; }
    }
}
