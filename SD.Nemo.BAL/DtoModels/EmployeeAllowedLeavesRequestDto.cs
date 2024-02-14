using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeAllowedLeavesRequestDto
    {
        public Guid EmployeeAllowedLeavesId { get; set; }
        public Guid LeavesPolicyId { get; set; }
        public Guid EmployeeId { get; set; }
    }
}
