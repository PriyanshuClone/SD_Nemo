using Microsoft.AspNetCore.Identity;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Employee : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? TenantSchema { get; set; }
        public string? GroupTenant { get; set; }

        public virtual ICollection<CompanyGroup> CompanyGroups { get; set; }

        public virtual ICollection<EmployeeRole> EmployeeRoles { get; set; }
        public virtual ICollection<EmployeeContactDetail> EmployeeContactDetailes { get; set; }
        public virtual ICollection<GroupTenantMapping> GroupTenantMappings { get; set; }
        public virtual ICollection<EmployeeResponsblityMapping> EmployeeResponsblityMappings { get; set; }


    }
}
