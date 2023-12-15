using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeMonthlyPayDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid EmployeeAttendanceId { get; set; }
        public Guid GuidEmployeeCtcdetailsId { get; set; }
        public string PayMonth { get; set; } = null!;
        public string? Remarks { get; set; }
    }
}
