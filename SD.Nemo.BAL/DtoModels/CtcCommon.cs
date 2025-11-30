
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CtcCommon
    {
        //public Guid CtcDetailsId { get; set; }
        //public Guid EmployeeCtcId { get; set; }
        //public Guid PayHeadId { get; set; }
        //public decimal PayHeadAmount { get; set; }
        //public int Status { get; set; }

        ////public Guid EmployeeCtcId { get; set; }
        //public Guid PayHeadTemplateId { get; set; }
        //public Guid EmployeeId { get; set; }
        //public DateTime EffectiveDate { get; set; }
        //public decimal CtcAmount { get; set; }
        //public int Status { get; set; }
        public Guid EmployeeCtcId { get; set; }
        public Guid? PayHeadTemplateId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal? CtcAmount { get; set; }
        public decimal? MonthlyCtcAmount { get; set; }

        public int Status { get; set; }

        public IEnumerable<EmployeeCtcDetailRequestDto> employeeCtcDetailRequestDtos { get; set; }


    }
}
