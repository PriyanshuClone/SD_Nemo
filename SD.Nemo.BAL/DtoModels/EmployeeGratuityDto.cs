using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeGratuityDto
    {

        public Guid Id { get; set; }

        public decimal gratuityLimit { get; set; }
        public int yearsServed { get; set; }
        public int monthsServed { get; set; }
        public decimal gratuityAmount { get; set; }
        public bool OverrideMaxGratutityAmount { get; set; }

        public decimal EmployerMaxGratuityAmount { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid GratuituRuleId { get; set; }
        public int Status { get; set; }

    }
}
