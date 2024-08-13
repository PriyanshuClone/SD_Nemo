using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryBulkUpdateDto
    {

        public IEnumerable<SalaryUpdateDto> SalaryUpdateDtos { get; set; }


    }
}
