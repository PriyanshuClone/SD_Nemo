using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LastSalaryWithDeductionsDto
    {

        public SalaryDto Salary { get; set; }
        public List<SalaryDetailDto> DeductionDetails { get; set; }

    }
}
