using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Roles_DL : IRoles_DL
    {
        private readonly UserManager<TblEmployee> _userManager;
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly RoleManager<IdentityRole> _roleManager;

        public Roles_DL(UserManager<TblEmployee> userManager, SD_NemoDbContext SD_NemoDbContext,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _SD_NemoDbContext = SD_NemoDbContext;
            _roleManager = roleManager;
        }

        public async Task<IdentityRole> CreateRole(IdentityRole role)
        {
            // avoid duplicate role
            if (!_roleManager.RoleExistsAsync(role.Name).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(role.Name)).GetAwaiter().GetResult();
            }
            return role;
        }

        public List<IdentityRole> RoleList()
        {
            var result = _SD_NemoDbContext;
            return result.Roles.ToList();
        }

        public async Task<IdentityRole> RoleById(string RoleById)
        {
            var result = await _SD_NemoDbContext.Roles.FindAsync(RoleById);
            return result;
        }

        public async Task<IdentityRole> RoleUpdate(IdentityRole role)
        {
            _SD_NemoDbContext.Entry(role).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return role;
        }

        public async Task<bool> DeleteRole(string RoleById)
        {
            var Role = await _SD_NemoDbContext.Roles.FirstOrDefaultAsync(x => x.Id == RoleById);
            var result = _SD_NemoDbContext.Roles.Remove(Role);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //..........................x......................................................x........................................x



        public async Task<RoleMaster> CreateRoleMaster(RoleMaster roleMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(roleMaster);
            _SD_NemoDbContext.SaveChanges();
            return roleMaster;
        }

        public List<RoleMaster> RoleMasterList()
        {
            var result = _SD_NemoDbContext;
            return result.RoleMasters.ToList();
        }

        public async Task<RoleMaster> RoleMasterById(Guid RoleMasterById)
        {

            var result = await _SD_NemoDbContext.RoleMasters.FirstOrDefaultAsync(x => x.RoleID == RoleMasterById);

            return result;

        }
        public async Task<RoleMaster> RoleMasterUpdate(RoleMaster roleMaster)
        {
            _SD_NemoDbContext.Entry(roleMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return roleMaster;
        }

        public async Task<bool> DeleteRoleMaster(Guid RoleMasterById)
        {
            var RoleToDelet = await _SD_NemoDbContext.RoleMasters.FirstOrDefaultAsync(x => x.RoleID == RoleMasterById);
            var result = _SD_NemoDbContext.RoleMasters.Remove(RoleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        ////MenuRoleMapping..........................x.........................................x...................................................x............................x

        //public async Task<MenuRoleMapping> CreateMenuRoleMapping(MenuRoleMapping menuRoleMapping)
        //{
        //    var result = await _SD_NemoDbContext.AddAsync(menuRoleMapping);
        //    _SD_NemoDbContext.SaveChanges();
        //    return menuRoleMapping;
        //}

        //public List<MenuRoleMapping> MenuMasterRoleMappingList()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.MenuRoleMappings.ToList();
        //}

        //public async Task<MenuRoleMapping> MenuMasterRoleMappingById(Guid MenuRoleMappingId)
        //{

        //    var result = await _SD_NemoDbContext.MenuRoleMappings.FirstOrDefaultAsync(x => x.MenuRoleMappingId == MenuRoleMappingId);

        //    return result;

        //}
        //public async Task<MenuRoleMapping> MenuMasterRoleMappingUpdate(MenuRoleMapping menuRoleMapping)
        //{
        //    _SD_NemoDbContext.Entry(menuRoleMapping).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return menuRoleMapping;
        //}

        //public async Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId)
        //{
        //    var menuToDelet = await _SD_NemoDbContext.MenuRoleMappings.FirstOrDefaultAsync(x => x.MenuRoleMappingId == MenuRoleMappingId);
        //    var result = _SD_NemoDbContext.MenuRoleMappings.Remove(menuToDelet);
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return true;
        //}



    }
}
