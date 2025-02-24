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
            public Guid EmployeeCtcDetailId { get; set; }
            public decimal Value { get; set; }
            public Guid EmployeeStatutoryIdentityNoId { get; set; }
            public string TdsRegime { get; set; }

      
        }

     
    }

