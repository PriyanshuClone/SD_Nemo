using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Roles_BL : IRoles_BL
    {
        public readonly IRoles_DL _roles_DL;
        public readonly IMapper _mapper;

        public Roles_BL(IRoles_DL roles_DL, IMapper mapper)
        {
            _roles_DL = roles_DL;
            _mapper = mapper;
        }
        public async Task<RolesResponseDto> CreateRole(RolesRequestDto role)
        {
            var tblroles = _mapper.Map<IdentityRole>(role);
            var result = await _roles_DL.CreateRole(tblroles);
            RolesResponseDto rolesResponseDto = new RolesResponseDto();
            if (result != null)
            {
                rolesResponseDto.IsSuccessfulRoles = true;
            }
            else
            {
                rolesResponseDto.Errors = new List<string>();
            }
            return rolesResponseDto;
        }

        public List<RolesRequestDto> RoleList()
        {
            List<IdentityRole> Rolefromdb = _roles_DL.RoleList();
            List<RolesRequestDto> rolesRequestDto = _mapper.Map<List<RolesRequestDto>>(Rolefromdb);
            return rolesRequestDto;
        }

        public async Task<RolesRequestDto> RoleById(string roleId)
        {
            var Rolerequest = await _roles_DL.RoleById(roleId);
            RolesRequestDto rolesRequestDto = _mapper.Map<RolesRequestDto>(Rolerequest);
            return rolesRequestDto;
        }

        public async Task<RolesResponseDto> RoleUpdate(RolesRequestDto role)
        {
            IdentityRole identityRole = _mapper.Map<IdentityRole>(role);

            var result = await _roles_DL.RoleUpdate(identityRole);
            RolesResponseDto rolesResponseDto = new RolesResponseDto();
            if (result != null)
            {
                rolesResponseDto.IsSuccessfulRoles = true;
            }
            else
            {
                rolesResponseDto.Errors = new List<string>();
            }
            return rolesResponseDto;
        }

        public async Task<bool> DeleteRole(string roleId)
        {
            var RoleToDelete = await _roles_DL.DeleteRole(roleId);
            return RoleToDelete != null;
        }



        //...................x....................................x............................................x



        public async Task<RoleMasterResponseDto> CreateRoleMaster(RoleMasterDto roleMasterDto)
        {
            var Role = _mapper.Map<RoleMaster>(roleMasterDto);
            var result = await _roles_DL.CreateRoleMaster(Role);
            RoleMasterResponseDto roleMasterResponseDto = new RoleMasterResponseDto();
            if (result != null)
            {
                roleMasterResponseDto.IsSuccessfulRoleMaster = true;
            }
            else
            {
                roleMasterResponseDto.Errors = new List<string>();
            }
            return roleMasterResponseDto;
        }

        public List<RoleMasterDto> RoleMasterList()
        {
            List<RoleMaster> Rolefromdb = _roles_DL.RoleMasterList();
            List<RoleMasterDto> roleMasterDtos = _mapper.Map<List<RoleMasterDto>>(Rolefromdb);
            return roleMasterDtos;
        }

        public async Task<RoleMasterDto> RoleMasterById(Guid RoleMasterByID)
        {
            var Rolerequest = await _roles_DL.RoleMasterById(RoleMasterByID);
            RoleMasterDto roleMasterDto = _mapper.Map<RoleMasterDto>(Rolerequest);
            return roleMasterDto;
        }

        public async Task<RoleMasterResponseDto> RoleMasterUpdate(RoleMasterDto menuMasterDto)
        {
            RoleMaster roleMaster = _mapper.Map<RoleMaster>(menuMasterDto);

            var result = await _roles_DL.RoleMasterUpdate(roleMaster);
            RoleMasterResponseDto roleMasterResponseDto = new RoleMasterResponseDto();
            if (result != null)
            {
                roleMasterResponseDto.IsSuccessfulRoleMaster = true;
            }
            else
            {
                roleMasterResponseDto.Errors = new List<string>();
            }
            return roleMasterResponseDto;
        }

        public async Task<bool> DeleteRoleMaster(Guid RoleMasterByID)
        {
            var RoleToDelete = await _roles_DL.DeleteRoleMaster(RoleMasterByID);
            return RoleToDelete != null;
        }





        //MenuRoleMapping...........................x................................x..................................x...........................................x

        //public async Task<MenuMasterResponseDto> CreateMenuRoleMapping(MenuRoleMappingDto menuRoleMappingDto)
        //{
        //    var MenuRolw = _mapper.Map<MenuRoleMapping>(menuRoleMappingDto);
        //    var result = await _roles_DL.CreateMenuRoleMapping(MenuRolw);
        //    MenuMasterResponseDto menuMasterResponseDto = new MenuMasterResponseDto();
        //    if (result != null)
        //    {
        //        menuMasterResponseDto.IsSuccessfulMenuMaster = true;
        //    }
        //    else
        //    {
        //        menuMasterResponseDto.Errors = new List<string>();
        //    }
        //    return menuMasterResponseDto;
        //}

        //public List<MenuRoleMappingDto> MenuMasterRoleMappingList()
        //{
        //    List<MenuRoleMapping> menufromdb = _roles_DL.MenuMasterRoleMappingList();
        //    List<MenuRoleMappingDto> menuRoleMasterDtos = _mapper.Map<List<MenuRoleMappingDto>>(menufromdb);
        //    return menuRoleMasterDtos;
        //}

        //public async Task<MenuRoleMappingDto> MenuMasterRoleMappingById(Guid MenuRoleMappingId)
        //{
        //    var MenuRolerequest = await _roles_DL.MenuMasterRoleMappingById(MenuRoleMappingId);
        //    MenuRoleMappingDto menuRoleMasterDto = _mapper.Map<MenuRoleMappingDto>(MenuRolerequest);
        //    return menuRoleMasterDto;
        //}

        //public async Task<MenuMasterResponseDto> MenuMasterRoleMappingUpdate(MenuRoleMappingDto menuRoleMappingDto)
        //{
        //    MenuRoleMapping menuRoleMaster = _mapper.Map<MenuRoleMapping>(menuRoleMappingDto);

        //    var result = await _roles_DL.MenuMasterRoleMappingUpdate(menuRoleMaster);
        //    MenuMasterResponseDto menuMasterResponseDto = new MenuMasterResponseDto();
        //    if (result != null)
        //    {
        //        menuMasterResponseDto.IsSuccessfulMenuMaster = true;
        //    }
        //    else
        //    {
        //        menuMasterResponseDto.Errors = new List<string>();
        //    }
        //    return menuMasterResponseDto;
        //}

        //public async Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId)
        //{
        //    var MenuRoleToDelete = await _roles_DL.DeleteMenuMasterRoleMapping(MenuRoleMappingId);
        //    return MenuRoleToDelete != null;
        //}


























    }
}
