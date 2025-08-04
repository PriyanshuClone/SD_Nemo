using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeCtcDetailDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DesignationName { get; set; }
        public string PayHeadName { get; set; }
        public decimal Value { get; set; }
    }
}
