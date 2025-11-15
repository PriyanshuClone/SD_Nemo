using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AttendencePolicyDto
    {
        public Guid PolicyId { get; set; }
        public int LateInToHalfDay { get; set; }
        public int EarlyOutToHalfDay { get; set; }
        public int HalfDaysToLeave { get; set; }
        public int UninformedLeaveDeduction { get; set; }
        public int Status { get; set; }
    }
}
