using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IRoles_BL
    {
        Task<RolesResponseDto> CreateRole(RolesRequestDto role);

        //List<RolesRequestDto> RoleList();

        List<RolesRequestDto> RoleList(Guid? companyBranchId = null);
        Task<RolesRequestDto> RoleById(Guid roleId);

        Task<RolesResponseDto> RoleUpdate(RolesRequestDto role);

        Task<bool> DeleteRole(Guid roleId);

        //.....................x..........................x....................................x

        Task<RoleMasterResponseDto> CreateEmployeeRole(EmployeeRoleDto UserForRoleDto);

        List<RoleRequestFieldDto> EmployeeRoleList(string Emial);

        Task<RoleRequestFieldDto> EmployeeRoleById(int EmployeeRoleById);

        Task<RoleMasterResponseDto> EmployeeRoleUpdate(EmployeeRoleDto UserForRoleDto);

        Task<bool> DeleteEmployeeRole(string email, Guid roleId);

        ////MenuRoleMapping............x.................................x............................................x..............................................x
        Task<MenuMasterResponseDto> CreateMenuRoleMapping(MenuRoleMappingDto UserForMenu);

        List<MenuRoleMappingFieldDto> MenuMasterRoleMappingList();

        List<MenuRoleMappingFieldDto> MenuMasterRoleMappingListbyRoleID(Guid RoleId);


        Task<MenuRoleMappingFieldDto> MenuMasterRoleMappingById(Guid MenuRoleMappingId);

       // Task<MenuMasterResponseDto> MenuMasterRoleMappingUpdate(MenuRoleMappingDto UserForMenuDto);
        Task<MenuMasterResponseDto> MenuMasterRoleMappingUpdate(List<MenuRoleMappingDto> menuRoleMappingDtos);
        Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId);

    }
}
