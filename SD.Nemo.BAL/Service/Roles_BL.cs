using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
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
    }
}
