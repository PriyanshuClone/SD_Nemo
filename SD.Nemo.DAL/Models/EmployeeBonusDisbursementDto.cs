using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeBonusDisbursementDto
    {
        public Guid EmployeeId { get; set; }
        public string DisbursementMonth { get; set; }
        public decimal? DisbursementAmount { get; set; }
    }
}
