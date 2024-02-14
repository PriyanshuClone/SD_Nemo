using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeLeavesTakenResponseDto
    {
        public bool IsSuccessfulEmployeeLeavesTaken { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
