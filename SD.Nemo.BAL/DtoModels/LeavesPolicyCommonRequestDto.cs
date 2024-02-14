using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeavesPolicyCommonRequestDto
    {
        public Guid LeavesPolicyId { get; set; }
        public Guid LeavesTypeId { get; set; }
        public int NoOfLeavesAllowed { get; set; }
        public string Frequency { get; set; } = null!;
        public string LeaveTypeName { get; set; } = null!;
        public string LeaveDisplayname { get; set; } = null!;
    }
}
