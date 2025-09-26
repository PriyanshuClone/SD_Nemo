using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeAttendanceSourceDto
    {
        public Guid EmployeeAttendanceSouceId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid SourceID { get; set; }
        public int? BiometricCode { get; set; }
    }
}
