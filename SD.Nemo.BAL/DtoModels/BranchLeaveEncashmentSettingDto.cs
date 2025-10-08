using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BranchLeaveEncashmentSettingDto
    {
        public Guid? BranchLeaveId { get; set; }  
        public Guid? CompanyBranchId { get; set; }
        public int? MaxEncashmentDays { get; set; }
        public int? MinLeaveBalance { get; set; }
        public decimal? TaxExemptionLimit { get; set; }
        public decimal? TDSRate { get; set; }
        public string? Remark { get; set; }
        public string? Status { get; set; }
    }

    public class BranchLeaveEncashmentSettingsDto
    {
        public Guid? CompanyBranchId { get; set; }
        public int? MaxEncashmentDays { get; set; }
        public int? MinLeaveBalance { get; set; }
        public decimal? TaxExemptionLimit { get; set; }
        public decimal? TDSRate { get; set; }
        public string? Remark { get; set; }
        public string? Status { get; set; }
    }
}
