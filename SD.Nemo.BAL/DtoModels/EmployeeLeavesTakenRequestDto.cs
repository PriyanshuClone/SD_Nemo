using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeLeavesTakenRequestDto
    {
        [Key]
        public Guid EmployeeLeavesTakenId { get; set; }
        public Guid EmployeeAllowedLeavesId { get; set; }
        public int NoOfLeavesTaken { get; set; }
        public DateTime DateOfLeave { get; set; }
    }
}
