using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public  class tblLeaveApplyResponseDto
    {
        public bool IsSuccessfulLeaveApply { get; set; } 
        public List<string> Errors { get; set; }
    }
}
