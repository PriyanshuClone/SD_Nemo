using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeMovementDto
    {
        public Guid MovementID { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid SourceID { get; set; }
        public Guid ShiftID { get; set; }
        public Guid branchOtSettingId { get; set; }

        public string MovementType { get; set; }
        public DateTime MovementTime { get; set; }

    }
}
