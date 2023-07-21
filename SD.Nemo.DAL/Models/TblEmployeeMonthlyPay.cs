using MessagePack;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeMonthlyPayDto
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid GuidEmployeeMonthlyPayId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidEmployeeAttendanceId { get; set; }
        public Guid GuidEmployeeCtcdetailsId { get; set; }
        public string TPayMonth { get; set; } = null!;
        public string? TRemarks { get; set; }
    }
}
