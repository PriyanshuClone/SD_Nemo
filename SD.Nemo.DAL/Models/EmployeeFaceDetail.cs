using SD_Nemo_API.Data;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeFaceDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid EmployeeFaceDetailId { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid? EmployeeAttendanceSouceId { get; set; }

        [ForeignKey(nameof(EmployeeAttendanceSouceId))]
        public virtual EmployeeAttendanceSource? EmployeeAttendanceSource { get; set; }

        public Guid? ShiftId { get; set; }

        [ForeignKey(nameof(ShiftId))]
        public virtual Shift? Shift { get; set; }

        public string FaceDescriptor { get; set; } // Stored as JSON string
    }
}
