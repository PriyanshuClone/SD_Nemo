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
        Task<IdentityRole> CreateRole(IdentityRole role);

        List<IdentityRole> RoleList();

        Task<IdentityRole> RoleById(string RoleById);

        Task<IdentityRole> RoleUpdate(IdentityRole role);

        Task<bool> DeleteRole(string RoleById);

        //.............................x........................x.........................x..................x

        Task<RoleMaster> CreateRoleMaster(RoleMaster roleMaster);

        List<RoleMaster> RoleMasterList();

        Task<RoleMaster> RoleMasterById(Guid RoleMasterById);

        Task<RoleMaster> RoleMasterUpdate(RoleMaster roleMaster);

        Task<bool> DeleteRoleMaster(Guid RoleMasterById);


        //MenuRoleMapping................x................................x..............................x..........................x

        //Task<MenuRoleMapping> CreateMenuRoleMapping(MenuRoleMapping menuRoleMapping);

        //List<MenuRoleMapping> MenuMasterRoleMappingList();

        //Task<MenuRoleMapping> MenuMasterRoleMappingById(Guid MenuRoleMappingId);

        //Task<MenuRoleMapping> MenuMasterRoleMappingUpdate(MenuRoleMapping menuRoleMapping);

        //Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId);


    }
}
