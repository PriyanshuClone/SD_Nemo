using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class ShiftEmployeeReportDto
    {
        public Guid ShiftId { get; set; }
        public string ShiftName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int TotalEmployees { get; set; }
        public string ShiftStartDays { get; set; }
        public string ShiftEndDays { get; set; }
        public int NoOFEmployeesInShift { get; set; }
        public Guid BranchID { get; set; }

        public List<EmployeeBasicDetail> Employees { get; set; }
    }
}
