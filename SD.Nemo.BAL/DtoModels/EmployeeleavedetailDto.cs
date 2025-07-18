using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeleavedetailDto
    {
     
            public Guid EmployeeleaveDetailID { get; set; }
            public Guid EmployeeId { get; set; }
            public Guid? UtilityFinancialYearId { get; set; }
            public Guid? LeavetypeId { get; set; }

            public decimal? TotalEntitlement { get; set; }
            public decimal? TotalAccumulated { get; set; }
            public decimal? Availed { get; set; }
            public decimal? TotalAvailable { get; set; }
            public decimal? TotalApplied { get; set; }

        }

    public class EmployeeleavedetailResponseDto
    {

        public Guid EmployeeleaveDetailID { get; set; }
        public Guid EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public Guid? UtilityFinancialYearId { get; set; }
        public Guid? LeavetypeId { get; set; }
        public string? LeaveTypeName { get; set; }

        public decimal? TotalEntitlement { get; set; }
        public decimal? TotalAccumulated { get; set; }
        public decimal? Availed { get; set; }
        public decimal? TotalAvailable { get; set; }
        public decimal? TotalApplied { get; set; }

    }

}

