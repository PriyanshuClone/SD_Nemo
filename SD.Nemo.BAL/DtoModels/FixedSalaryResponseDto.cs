using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class FixedSalaryResponseDto
    {
        public Guid SalaryID { get; set; }
        public string Month { get; set; }
        public string SalaryYear { get; set; }
        public Guid? EmployeeId { get; set; }

        public decimal FixedBasicValue { get; set; }
    }
}
