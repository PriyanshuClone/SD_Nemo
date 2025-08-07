using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class SalaryComponentDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeFirstName { get; set; }
        public string EmployeeLastname { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? DateOfExit { get; set; }
        public string PayHeadName { get; set; }
        public decimal Value { get; set; }
    }

    public class SalaryComponentPostDto
    {
        public Guid EmployeeId { get; set; }
        public DateTime? DateOfExit { get; set; }  
        public decimal DA { get; set; }
        public decimal Commission { get; set; }
    }


}
