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
    public class BonusDisbursementFieldResponseDto
    {
        public Guid BonusDisbursementId { get; set; }

        public Guid UtilityFinancialYearId { get; set; }
        public UtilityFinancialYear utilityFinancialYear { get; set; }

        public Guid BonusFreezingId { get; set; }
        public BonusFreezing BonusFreezing { get; set; }
        public Guid CompanyBranchID { get; set; }

        public virtual CompanyBranch CompanyBranch { get; set; }

        public Guid? DepartmentId { get; set; }
        public Department Department { get; set; }


        public Guid? DesignationId { get; set; }
        public Designation Designation { get; set; }

        public string? DisbursementMonth { get; set; }

        public decimal? DisbursementAmount { get; set; }
    }
}
