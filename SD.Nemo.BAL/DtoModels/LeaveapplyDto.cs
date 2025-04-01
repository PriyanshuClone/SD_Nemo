using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeaveapplyDto
    {

            public Guid LeaveApplyId { get; set; }  
            public Guid EmployeeId { get; set; }  
            public DateTime Startdate { get; set; }  
            public DateTime Enddate { get; set; }  
            public string RequestStatus { get; set; } = "Pending";
            public string Description { get; set; }
           public int? LeaveSettingMasterId { get; set; }
            public int LeavetypeId { get; set; }  
        }

    }

