using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BranchOvertimeSettingDto
    {
        public Guid BranchOvertimeSettingID { get; set; }

        public Guid CompanyBranchId { get; set; }

        public decimal OTDailyLimit { get; set; }
        public decimal OTWeeklyLimit { get; set; }
        public decimal OTMonthlyLimit { get; set; }
        public decimal OTQuarterlyLimit { get; set; }
        public decimal OTAnuualyLimit { get; set; }

        public string NormalOTRateMultiplierBase { get; set; }
        public string NormalOTRate { get; set; }
        public string HolidayOTRateMultiplierBase { get; set; }
        public string HolidayOTRate { get; set; }
        public string BookKeeping { get; set; }

        public decimal ThresholdHours { get; set; }
        public decimal MaxHours { get; set; }
        public decimal EarlyEntryIncl { get; set; }
        public int Status { get; set; }


    }
}
