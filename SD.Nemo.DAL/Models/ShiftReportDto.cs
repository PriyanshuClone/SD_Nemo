using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class ShiftReportDto
    {
        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public int TotalShifts { get; set; }
        public List<Shift> Shifts { get; set; }
    }
}
