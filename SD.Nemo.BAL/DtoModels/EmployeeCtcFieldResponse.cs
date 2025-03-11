using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public  class EmployeeCtcFieldResponse
    {


        public Guid EmployeeCtcId { get; set; }
        public Guid? PayHeadTemplateId { get; set; }

        public PayHeadTemplate PayHeadTemplate { get; set; }
        public Guid EmployeeId { get; set; }

        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal? CtcAmount { get; set; }
        public decimal? MonthlyCtcAmount { get; set; }

        public int Status { get; set; }
       
        public  ICollection<EmployeeCtcDetailFeildResponseDto> EmployeeCtcDetailFeildResponseDtos { get; set; }


    }
}
