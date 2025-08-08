using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class GratuityPostDto
    {
        public string ServicePeriod { get; set; }
        public decimal LastSalary { get; set; }
        public decimal? FinalAmount { get; set; }
        public string Status { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid GratuityRuleId { get; set; }
    }

  
}

