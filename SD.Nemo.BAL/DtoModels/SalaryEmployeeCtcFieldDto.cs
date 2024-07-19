using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryEmployeeCtcFieldDto
    {
        public ICollection<EmployeeCtcDetailFeildResponseDto> EmployeeCtcDetailFeildResponseDtos { get; set; }

    }
}
