using Microsoft.AspNetCore.Identity;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IRoles_DL
    {
        Task<Role> CreateRole(Role role);

        List<Role> RoleList();

        Task<Role> RoleById(string RoleById);

        Task<Role> RoleUpdate(Role role);

        Task<bool> DeleteRole(string RoleById);

        //.............................x........................x.........................x..................x

        Task<Role> CreateRoleMaster(Role roleMaster);

        List<Role> RoleMasterList();

        Task<Role> RoleMasterById(Guid RoleMasterById);

        Task<Role> RoleMasterUpdate(Role roleMaster);

        Task<bool> DeleteRoleMaster(Guid RoleMasterById);


        //MenuRoleMapping................x................................x..............................x..........................x

        Task<MenuRoleMapping> CreateMenuRoleMapping(MenuRoleMapping menuRoleMapping);

        List<MenuRoleMapping> MenuMasterRoleMappingList();

        Task<MenuRoleMapping> MenuMasterRoleMappingById(Guid MenuRoleMappingId);

        Task<MenuRoleMapping> MenuMasterRoleMappingUpdate(MenuRoleMapping menuRoleMapping);

        Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId);


    }
}
