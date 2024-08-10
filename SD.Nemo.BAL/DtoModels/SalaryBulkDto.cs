using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryBulkDto
    {
        public IEnumerable<SalaryDto> salaryDtos { get; set; }

    }
}
