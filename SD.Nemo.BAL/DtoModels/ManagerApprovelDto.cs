using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ManagerApprovelDto
    {
        public Guid RegularizationRequestId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public string RegularizationTypeName { get; set; }
        public DateTime DateOfRegularization { get; set; }
        public string ReasonForRegularization { get; set; }
        public Guid RegularizationTypeId { get; set; }

        public Guid? ManagerId { get; set; }
        public virtual EmployeeBasicDetail Manager { get; set; }
    
        public int  leaveRequestStatus { get; set; }
        public int Status { get; set; }

    }
}
