using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public  class EmployeeCtcFieldResponse
    {
        public Guid EmployeeCtcId { get; set; }
      
        public DateTime EffectiveDate { get; set; }
        public decimal CtcAmount { get; set; }

        public Guid PayHeadTemplateId { get; set; }
        public PayHeadTemplate PayHeadTemplate { get; set; }
        public Guid EmployeeId { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public int Status { get; set; }
    }
}
