using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcDetailFeildResponseDto
    {
        public Guid CtcDetailsId { get; set; }

        public Guid EmployeeCtcId { get; set; }
        public Guid PayHeadId { get; set; }
        public decimal PayHeadAmount { get; set; }
        public int Status { get; set; }
        public EmployeeCtc EmployeeCtc { get; set; }

    }
}
