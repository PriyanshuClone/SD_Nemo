using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeDataResponseDto
    {
        public Guid EmployeeId { get; set; }
        public List<EmployeeCtc> EmployeeCtcs { get; set; }
        public List<EmployeeAttendance> Attendances { get; set; }
        public List<Salary> Salaries { get; set; }
    }
}
