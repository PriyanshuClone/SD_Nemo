using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeLeavemaxandminEncashmentDto
    {
        public Guid? EmployeeId { get; set; }
        public Guid? LeaveTypeMasterId { get; set; }
        public int? NoOfDaysToEncash { get; set; }
        public int? MaxEncashmentDays { get; set; }
        public int? MinLeaveBalance { get; set; }
        public decimal? TaxExemptionLimit { get; set; }
        public decimal? TDSRate { get; set; }
        public string? ApplicationDate { get; set; }
        public string? Status { get; set; }
    }
}
