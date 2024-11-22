using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AttendanceRegularizationRequestsDto
    {
        public Guid RegularizationRequestId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid RegularizationTypeId { get; set; }

        public DateTime DateOfRegularization { get; set; }
  
        public string RegularizationTypeName { get; set; }
        public string CheckType { get; set; }

        public string Time { get; set; }

        public string ReasonForRegularization { get; set; }
        public int Status { get; set; }

    }
}
