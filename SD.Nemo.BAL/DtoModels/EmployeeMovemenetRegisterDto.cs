using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    

    public class EmployeeMovemenetRegisterDto
    {
    
        public Guid EmployeeId { get; set; }
        
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public List<MovementDto> Movements { get; set; } = new List<MovementDto>();
    }
    public class MovementDto
    {
        public Guid MovementID { get; set; }
        public Guid SourceID { get; set; }
        public Guid ShiftID { get; set; }

        public DateTime Time { get; set; }
        public string Type { get; set; }
        public string Source { get; set; }
    }



}
