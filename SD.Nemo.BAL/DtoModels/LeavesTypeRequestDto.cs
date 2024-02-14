using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeavesTypeRequestDto
    {
        [Key]
        public Guid LeavesTypeId { get; set; }
        public string LeaveTypeName { get; set; } = null!;
        public string LeaveDisplayname { get; set; } = null!;
    }
}
