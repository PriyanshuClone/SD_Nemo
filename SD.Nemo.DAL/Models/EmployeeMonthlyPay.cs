using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeMonthlyPayDto
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid GuidEmployeeMonthlyPayId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidEmployeeAttendanceId { get; set; }
        public Guid GuidEmployeeCtcdetailsId { get; set; }
        public string PayMonth { get; set; } = null!;
        public string? Remarks { get; set; }
    }
}
