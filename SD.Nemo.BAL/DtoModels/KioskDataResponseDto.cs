using System;
using System.Collections.Generic;

namespace SD.Nemo.BAL.DtoModels
{
    public class KioskDataResponseDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public Guid? EmployeeAttendanceSouceId { get; set; }
        public Guid? ShiftId { get; set; }
        public List<float> Descriptor { get; set; }
    }
}
