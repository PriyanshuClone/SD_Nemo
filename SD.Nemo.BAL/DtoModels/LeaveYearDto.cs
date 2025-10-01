using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeaveYearDto
    {
        public Guid? LeaveYearId { get; set; }
        public string? LeaveYearName { get; set; }
        public string? LeaveyearStartDate { get; set; }
        public string? LeaveyearEndDate { get; set; }
        public int? Status { get; set; }
        public Guid? CompanyId { get; set; }
    }
    public class AddLeaveYearDto
    {
        public string? LeaveYearName { get; set; }
        public string? LeaveyearStartDate { get; set; }
        public string? LeaveyearEndDate { get; set; }
        public int? Status { get; set; }
        public Guid? CompanyId { get; set; }
    }


}
