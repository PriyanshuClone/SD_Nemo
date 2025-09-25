using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class AttendanceDtos
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }

        public bool IsLateIn { get; set; }
        public bool IsEarlyOut { get; set; }

        public int HalfDays { get; set; }
        public int Leaves { get; set; }
        public int SalaryDeductionDays { get; set; }
    }
}
