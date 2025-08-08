using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Roledata
    {
        private static Role CreateRole(Guid id, string name, string displayName,string remarks, int status)
        {
            return new Role
            {
                RoleID = id,
                RoleName = name,
                RoleDisplayName = displayName,
                Remarks = remarks,
                Status = status
            };
        }

        public static List<Role> Roles = new List<Role>
        {
           CreateRole(Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109"), "Admin", "Admin", "Testing", 1),
           CreateRole(Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67"), "HR", "HR","Testing", 1),
           CreateRole(Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67"), "Manager", "Manager","Testing", 1),
           CreateRole(Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67"), "Employee", "Employee","Testing", 1)
        };
    }
}
