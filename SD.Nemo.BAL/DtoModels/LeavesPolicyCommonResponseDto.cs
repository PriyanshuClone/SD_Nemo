using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeavesPolicyCommonResponseDto
    {
        public bool IsSuccessfulLeavesPolicy { get; set; }
        public bool IsSuccessfulLeavesType { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
