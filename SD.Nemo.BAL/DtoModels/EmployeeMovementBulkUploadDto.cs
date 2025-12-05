using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeMovementBulkUploadDto
    {
        public Guid MovementID { get; set; } 
        public Guid EmployeeId { get; set; }
        public Guid SourceID { get; set; }
        public string MovementType { get; set; } 
        public DateTime MovementTime { get; set; } 
    }
}
