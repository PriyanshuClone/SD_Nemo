using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryDetailFieldDto
    {
        public Guid SalaryDetailId { get; set; }
        public decimal Amount { get; set; }

        public Guid SalaryID { get; set; }
       

        public Guid PayHeadId { get; set; }
        public PayHead PayHead { get; set; }

        public Guid EmployeeCtcDetailId { get; set; }
      
        public EmployeeCtcDetail EmployeeCtcDetail { get; set; }
    }
}
