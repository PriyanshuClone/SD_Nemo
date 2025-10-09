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
        public Guid? RegularizationTypeId { get; set; }

        public Guid? ManagerId { get; set; }
        public virtual EmployeeBasicDetail Manager { get; set; }
    
        public int ApproverStatus { get; set; }
        public int Status { get; set; }

    }

    public class ManagerleaveEncashment
    {

        public Guid EmployeeLeaveEncashmentId { get; set; }

        public Guid EmployeeId { get; set; }
        public string? EmployeefirstName { get; set; }

        public Guid LeaveYearId { get; set; }
        public string? LeaveYearName { get; set; }

        public Guid LeavetypeId { get; set; }
        public string? LeaveTypeName { get; set; }

        public string? ApplicationDate { get; set; }

        public int NoOfDaysToEncash { get; set; }

        public string? Reason { get; set; }

        public decimal Basic { get; set; }

        public decimal DA { get; set; }

        public decimal NetAmount { get; set; }

        public string? Status { get; set; }

        public Guid? ManagerId { get; set; }
        public string? ManagerName { get; set; }

        public Guid? ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; }



    }


}
