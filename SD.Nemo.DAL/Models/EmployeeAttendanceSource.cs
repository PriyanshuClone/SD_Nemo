using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeAttendanceSource: BaseClass
    {

        [Key]
        public Guid EmployeeAttendanceSouceId { get; set; }
        [Required]
        public Guid EmployeeId { get; set; }
        [Required]
        public Guid SourceID { get; set; }
        public int? BiometricCode { get; set; }
    }
}
