using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeRequestDto
    {
        public Guid EmployeeId { get; set; }
        public List<DateTime> MonthStartDates { get; set; }
    }
}
