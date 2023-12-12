using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePersonalDetailResponseDto
    {

        public bool IsSuccessfulEmployeePersonalDetailDto { get; set; }
        public IEnumerable<string>? Errors { get; set; }

    }
}
