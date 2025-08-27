using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeDailySummaryDto
    {
       public Guid EmployeeId { get; set; }
        public Guid ManagerId { get; set; }
        public string ManagerName { get; set; }
        //public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid MovementID { get; set; }
        public Guid ShiftID { get; set; }

        public Guid SourceID { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public DateTime MovementTime { get; set; }
        public string FirstIn { get; set; }
        public string LastOut { get; set; }
        public string TotalHours { get; set; }

    }
}
