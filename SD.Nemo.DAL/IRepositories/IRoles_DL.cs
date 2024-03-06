using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IRoles_DL
    {
        Task<IdentityRole> CreateRole(IdentityRole role);

        List<IdentityRole> RoleList();

        Task<IdentityRole> RoleById(string RoleById);

        Task<IdentityRole> RoleUpdate(IdentityRole role);

        Task<bool> DeleteRole(string RoleById);
    }
}
