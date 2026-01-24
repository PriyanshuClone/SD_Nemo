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

        //List<Role> RoleList();

        List<Role> RoleList(Guid? companyBranchId = null);

        Task<Role> RoleById(Guid RoleById);

        Task<Role> RoleUpdate(Role role);

        Task<bool> DeleteRole(Guid RoleById);

        //.............................x........................x.........................x..................x

        Task<EmployeeRole> CreateEmployeeRole(EmployeeRole employeeRole);

        List<EmployeeRole> EmployeeRoleList(string Email);

        Task<EmployeeRole> EmployeeRoleById(int EmployeeRoleById);

        Task<EmployeeRole> EmployeeRoleUpdate(EmployeeRole employeeRole);

        Task<bool> DeleteEmployeeRole(string email, Guid roleId);


        //MenuRoleMapping................x................................x..............................x..........................x

        Task<MenuRoleMapping> CreateMenuRoleMapping(MenuRoleMapping menuRoleMapping);

        List<MenuRoleMapping> MenuMasterRoleMappingList();

        List<MenuRoleMapping> MenuMasterRoleMappingListbyRoleID(Guid RoleId);


        Task<MenuRoleMapping> MenuMasterRoleMappingById(Guid MenuRoleMappingId);

       // Task<MenuRoleMapping> MenuMasterRoleMappingUpdate(MenuRoleMapping menuRoleMapping);

        Task DeleteMenuMasterRoleMappingByRoleID(Guid? roleId);
        Task AddMenuMasterRoleMappings(List<MenuRoleMapping> menuRoleMappings);
        Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId);


    }
}
