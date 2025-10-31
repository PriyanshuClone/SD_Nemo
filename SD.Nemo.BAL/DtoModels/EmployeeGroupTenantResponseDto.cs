using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeGroupTenantResponseDto
    {
        public string Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? TenantSchema { get; set; }

        public string PayStatus { get; set; }
        public int EmployeeCount { get; set; }
        public string? PayRunDate { get; set; }

        public string? CompanyName { get; set; }
        public string? CompanyLogo { get; set; }
    }
}
