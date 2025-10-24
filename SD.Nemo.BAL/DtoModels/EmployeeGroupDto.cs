using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeGroupDto
    {
        public string GroupTenant { get; set; }
        public List<EmployeeGroupTenantResponseDto> Employees { get; set; }
    }
}
