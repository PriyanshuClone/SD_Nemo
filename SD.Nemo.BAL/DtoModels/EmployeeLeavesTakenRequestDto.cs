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
        public Guid Id { get; set; }
        public Guid EmployeeAllowedLeavesId { get; set; }
        public int NoOfLeavesTaken { get; set; }
        public string DateOfLeave { get; set; }
    }
}
