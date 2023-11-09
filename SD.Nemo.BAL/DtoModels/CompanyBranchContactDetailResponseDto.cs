using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyBranchContactDetailResponseDto
    {
        public bool IsSuccessfulCompanyBranchDetailCreate { get; set; }
        public IEnumerable<string>? Errors { get; set; }

    }
}
