using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcCommanDto
    {
       

        public EmployeeCtcRequestDto employeeCtcRequestDto { get; set; }
        public IEnumerable<EmployeeCtcDetailRequestDto> employeeCtcDetailRequestDtos { get; set; }



    }
}
