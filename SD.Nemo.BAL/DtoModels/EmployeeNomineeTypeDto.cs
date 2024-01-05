using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeNomineeTypeDto
    {
        public Guid EmployeeNomineeTypeId { get; set; }
        public string NomineeType { get; set; } = null!;
    }
}
