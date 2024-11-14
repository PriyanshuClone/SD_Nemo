using SD.Nemo.BAL.DtoModels;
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

        List<RolesRequestDto> RoleList();

        Task<RolesRequestDto> RoleById(string roleId);

        Task<RolesResponseDto> RoleUpdate(RolesRequestDto role);

        Task<bool> DeleteRole(string roleId);

        //.....................x..........................x....................................x

        Task<RoleMasterResponseDto> CreateRoleMaster(RoleMasterDto UserForRoleDto);

        List<RoleMasterDto> RoleMasterList();

        Task<RoleMasterDto> RoleMasterById(Guid RoleMasterByID);

        Task<RoleMasterResponseDto> RoleMasterUpdate(RoleMasterDto UserForRoleDto);

        Task<bool> DeleteRoleMaster(Guid RoleMasterByID);

        ////MenuRoleMapping............x.................................x............................................x..............................................x
        //Task<MenuMasterResponseDto> CreateMenuRoleMapping(MenuRoleMappingDto UserForMenu);

        //List<MenuRoleMappingDto> MenuMasterRoleMappingList();

        //Task<MenuRoleMappingDto> MenuMasterRoleMappingById(Guid MenuRoleMappingId);

        //Task<MenuMasterResponseDto> MenuMasterRoleMappingUpdate(MenuRoleMappingDto UserForMenuDto);

        //Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId);

    }
}
