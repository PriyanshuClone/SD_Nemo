using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePayHeadDto
    {
        public string PayHeadName { get; set; }
        public decimal Value { get; set; }
        public int Status { get; set; }
        public Guid EmployeeId { get; set; }
    }
}
