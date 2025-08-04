using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AttendanceRegularizationRequestsDto
    {
        public string RequestType { get; set; }
        public Guid RegularizationRequestId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid RegularizationTypeId { get; set; }
        public Guid LeavetypeId { get; set; }
        public Guid LeaveSettingMasterId { get; set; }
        public int TotalDays { get; set; }
        public string RequestStatus { get; set; } = "Pending";
        public DateTime DateOfRegularization { get; set; }
        public string RegularizationTypeName { get; set; }
        public string CheckType { get; set; }
        public string Time { get; set; }
        public string ReasonForRegularization { get; set; }
        

    }

    
}
