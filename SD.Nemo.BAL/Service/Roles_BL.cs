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
            var tblroles = _mapper.Map<Role>(role);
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

        public List<RolesRequestDto> RoleList(Guid? companyBranchId = null)
        {
            List<Role> Rolefromdb = _roles_DL.RoleList(companyBranchId);
            List<RolesRequestDto> rolesRequestDto = _mapper.Map<List<RolesRequestDto>>(Rolefromdb);
            return rolesRequestDto;
        }


        public async Task<RolesRequestDto> RoleById(Guid roleId)
        {
            var Rolerequest = await _roles_DL.RoleById(roleId);
            RolesRequestDto rolesRequestDto = _mapper.Map<RolesRequestDto>(Rolerequest);
            return rolesRequestDto;
        }

        public async Task<RolesResponseDto> RoleUpdate(RolesRequestDto role)
        {
            Role identityRole = _mapper.Map<Role>(role);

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

        public async Task<bool> DeleteRole(Guid roleId)
        {
            var RoleToDelete = await _roles_DL.DeleteRole(roleId);
            return RoleToDelete != null;
        }



        //...................x....................................x............................................x



        public async Task<RoleMasterResponseDto> CreateEmployeeRole(EmployeeRoleDto employeeRoleDto)
        {
            var employeeRole = _mapper.Map<EmployeeRole>(employeeRoleDto);
            var result = await _roles_DL.CreateEmployeeRole(employeeRole);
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

        public List<RoleRequestFieldDto> EmployeeRoleList(string Email )
        {
            List<EmployeeRole> Rolefromdb = _roles_DL.EmployeeRoleList(Email);
            List<RoleRequestFieldDto> roleMasterDtos = _mapper.Map<List<RoleRequestFieldDto>>(Rolefromdb);
            return roleMasterDtos;
        }

        public async Task<RoleRequestFieldDto> EmployeeRoleById(int EmployeeRoleById)
        {
            var Rolerequest = await _roles_DL.EmployeeRoleById(EmployeeRoleById);
            RoleRequestFieldDto roleMasterDto = _mapper.Map<RoleRequestFieldDto>(Rolerequest);
            return roleMasterDto;
        }

        public async Task<RoleMasterResponseDto> EmployeeRoleUpdate(EmployeeRoleDto menuMasterDto)
        {
            EmployeeRole roleMaster = _mapper.Map<EmployeeRole>(menuMasterDto);

            var result = await _roles_DL.EmployeeRoleUpdate(roleMaster);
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

        public async Task<bool> DeleteEmployeeRole(Guid EmployeeRoleById)
        {
            var RoleToDelete = await _roles_DL.DeleteEmployeeRole(EmployeeRoleById);
            return RoleToDelete != null;
        }





        //MenuRoleMapping...........................x................................x..................................x...........................................x

        public async Task<MenuMasterResponseDto> CreateMenuRoleMapping(MenuRoleMappingDto menuRoleMappingDto)
        {
            var MenuRolw = _mapper.Map<MenuRoleMapping>(menuRoleMappingDto);
            var result = await _roles_DL.CreateMenuRoleMapping(MenuRolw);
            MenuMasterResponseDto menuMasterResponseDto = new MenuMasterResponseDto();
            if (result != null)
            {
                menuMasterResponseDto.IsSuccessfulMenuMaster = true;
            }
            else
            {
                menuMasterResponseDto.Errors = new List<string>();
            }
            return menuMasterResponseDto;
        }

        public List<MenuRoleMappingFieldDto> MenuMasterRoleMappingList()
        {
            List<MenuRoleMapping> menufromdb = _roles_DL.MenuMasterRoleMappingList();
            List<MenuRoleMappingFieldDto> menuRoleMappingFieldDtos = _mapper.Map<List<MenuRoleMappingFieldDto>>(menufromdb);
            return menuRoleMappingFieldDtos;
        }


        public List<MenuRoleMappingFieldDto> MenuMasterRoleMappingListbyRoleID(Guid RoleId)
        {
            List<MenuRoleMapping> menufromdb = _roles_DL.MenuMasterRoleMappingListbyRoleID(RoleId);
            List<MenuRoleMappingFieldDto> menuRoleMappingFieldDtos = _mapper.Map<List<MenuRoleMappingFieldDto>>(menufromdb);
            return menuRoleMappingFieldDtos;
        }


        public async Task<MenuRoleMappingFieldDto> MenuMasterRoleMappingById(Guid MenuRoleMappingId)
        {
            var MenuRolerequest = await _roles_DL.MenuMasterRoleMappingById(MenuRoleMappingId);
            MenuRoleMappingFieldDto menuRoleMappingField = _mapper.Map<MenuRoleMappingFieldDto>(MenuRolerequest);
            return menuRoleMappingField;
        }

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

        public async Task<MenuMasterResponseDto> MenuMasterRoleMappingUpdate(List<MenuRoleMappingDto> menuRoleMappingDtos)
        {
            var roleId = menuRoleMappingDtos.FirstOrDefault()?.RoleID;
            if (roleId == null || roleId == Guid.Empty)
            {
                return new MenuMasterResponseDto
                {
                    IsSuccessfulMenuMaster = false,
                    Errors = new List<string> { "Invalid Role ID" }
                };
            }

            // Step 1: Delete existing menu mappings for the given RoleID
            await _roles_DL.DeleteMenuMasterRoleMappingByRoleID(roleId);

            // Step 2: Insert new menu mappings
            var menuRoleMappings = _mapper.Map<List<MenuRoleMapping>>(menuRoleMappingDtos);
            await _roles_DL.AddMenuMasterRoleMappings(menuRoleMappings);

            // Step 3: Return response
            return new MenuMasterResponseDto
            {
                IsSuccessfulMenuMaster = true
            };
        }






        public async Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId)
        {
            var MenuRoleToDelete = await _roles_DL.DeleteMenuMasterRoleMapping(MenuRoleMappingId);
            return MenuRoleToDelete != null;
        }


























    }
}
