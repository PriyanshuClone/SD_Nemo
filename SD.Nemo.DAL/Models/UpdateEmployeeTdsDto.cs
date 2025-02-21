using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
   
        public class UpdateEmployeeTdsDto
        {
            public Guid EmployeeCtcId { get; set; }
            public Guid EmployeeId { get; set; }
            public List<EmployeeCtcDetailDto> EmployeeCtcDetails { get; set; }
            public EmployeeStatutoryIdentityDto EmployeeStatutoryIdentity { get; set; }
        }

        public class EmployeeCtcDetailDto
        {
            public Guid EmployeeCtcDetailId { get; set; }
            public decimal Value { get; set; }
        }

        public class EmployeeStatutoryIdentityDto
        {
            public Guid EmployeeStatutoryIdentityNoId { get; set; }
            public string TdsRegime { get; set; }
        }
    }

