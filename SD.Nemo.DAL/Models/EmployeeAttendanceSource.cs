using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeAttendanceSource: BaseClass
    {

        [Key]
        public Guid EmployeeAttendanceSouceId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid SourceID { get; set; }

        [ForeignKey(nameof(SourceID))]
        public AttendenceSource AttendenceSource { get; set; }
        public int? BiometricCode { get; set; }
    }
}
