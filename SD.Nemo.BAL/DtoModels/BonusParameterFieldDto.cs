using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BonusParameterFieldDto
    {
        public Guid BonusParameterId { get; set; }

        public decimal? MinimumBonusPercentage { get; set; }
        public decimal? MaximumBonusPercentage { get; set; }
        public decimal? EligbiltyMaxSalaryLimit { get; set; }
        public decimal? BonusCalculationCelling { get; set; }

        public decimal? MinimumWorkingDays { get; set; }

        public Guid? UtilityFinancialYearId { get; set; }
        public UtilityFinancialYear utilityFinancialYear { get; set; }
        public int Status { get; set; }
    }
}
