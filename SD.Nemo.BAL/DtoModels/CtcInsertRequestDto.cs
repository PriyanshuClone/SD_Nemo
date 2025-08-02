using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CtcInsertRequestDto
    {
        public Guid EmployeeId { get; set; }
        public List<CtcPayHeadDto> PayHeads { get; set; }
    }

    public class CtcPayHeadDto
    {
        public string PayHeadName { get; set; }
        public decimal Value { get; set; }
    }


    public class CtcDetailResponseDto
    {
        public string PayHeadName { get; set; }
        public decimal Value { get; set; }
    }

}
