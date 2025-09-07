using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class OvertimeBulkInsertRequestDto
    {
        public List<OverTimeMonthlyDetailRequestModelDto> MonthlyOvertimeDetails { get; set; } = new();

    }
}
