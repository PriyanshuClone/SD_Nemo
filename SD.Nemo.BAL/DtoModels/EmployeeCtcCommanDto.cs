using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcCommanDto
    {
        //public Guid EmployeeCtcId { get; set; }
        //public Guid PayHeadTemplateId { get; set; }
        //public Guid EmployeeId { get; set; }
        //public DateTime EffectiveDate { get; set; }
        //public decimal CtcAmount { get; set; }
        //public Guid EmployeeCtcDetailId { get; set; }
        //public Guid PayHeadId { get; set; }
        //public decimal Value { get; set; }
        //public int Status { get; set; }

        public EmployeeCtcRequestDto employeeCtcRequestDto { get; set; }
        public IEnumerable<EmployeeCtcDetailRequestDto> employeeCtcDetailRequestDtos { get; set; }



    }
}
