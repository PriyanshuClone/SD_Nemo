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
    public class EmployeeCtcRequestDto
    {
        [Key]
        public Guid EmployeeCtcId { get; set; }
        public Guid? PayHeadTemplateId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal? CtcAmount { get; set; }
        public decimal? MonthlyCtcAmount { get; set; }

        public int Status { get; set; }
    }
}
