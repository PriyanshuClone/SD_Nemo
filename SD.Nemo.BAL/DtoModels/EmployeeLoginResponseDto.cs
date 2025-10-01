using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeLoginResponseDto
    {
        public string? Email { get; set; }
        public string? Id { get; set; }
        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? TenantSchema { get; set; }

        public Guid? BranchID { get; set; }
        public string? BranchName { get; set; }

        public Guid? EmployeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? EmployeePhoto { get; set; }
        public ICollection<EmployeeRoleLoginDto?> employeeRoleLoginDtos { get; set; }

    }
}
