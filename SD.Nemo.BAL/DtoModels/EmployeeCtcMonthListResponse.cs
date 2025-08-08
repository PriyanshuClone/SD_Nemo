using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcMonthListResponse
    {
        public Guid EmployeeId { get; set; }
        public Guid EmployeeCtcId { get; set; }
        public List<DateTime> MonthStartDates { get; set; }
    }
}
