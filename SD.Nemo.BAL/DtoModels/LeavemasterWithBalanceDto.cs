using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeavemasterWithBalanceDto
    {
        public Guid LeaveTypeMasterId { get; set; }
        public Guid EmployeeId { get; set; }
        public string LeavetypeName { get; set; }
        public Guid BranchId { get; set; }
        public string? Description { get; set; }
        public int PaidLeave { get; set; }
        public int Carryforward { get; set; }
        public bool? Encashable { get; set; }
        public int Status { get; set; }


        public decimal? TotalEntitlement { get; set; }
        public decimal? TotalAccumulated { get; set; }
        public decimal? Availed { get; set; }
        public decimal? TotalAvailable { get; set; }
        public decimal? TotalApplied { get; set; }

    
    }
}
