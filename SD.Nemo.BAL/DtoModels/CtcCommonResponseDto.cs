using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CtcCommonResponseDto
    {
        public bool IsSuccessfulEmployeeCtc { get; set; }
        public bool IsSuccessfulEmployeeCtcDetail { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
