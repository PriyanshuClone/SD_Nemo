using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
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
        private readonly UserManager<Employee> _userManager;
        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly RoleManager<IdentityRole> _roleManager;

        public Roles_DL(UserManager<Employee> userManager, ITenantDbContextFactory dbContextFactory,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _dbContextFactory = dbContextFactory;
            _roleManager = roleManager;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<Role> CreateRole(Role role)
        {
            // avoid duplicate role
            using var _SD_NemoDbContext = GetDbContext();
            if (!_roleManager.RoleExistsAsync(role.RoleName).GetAwaiter().GetResult())
            {
                var result = await _SD_NemoDbContext.AddAsync(role);
                _SD_NemoDbContext.SaveChanges();
            }
            return role;
        }

        public List<Role> RoleList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.Roles.ToList();
        }

        public async Task<Role> RoleById(Guid RoleById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.Roles.FindAsync(RoleById);
            return result;
        }

        public async Task<Role> RoleUpdate(Role role)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(role).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return role;
        }

        public async Task<bool> DeleteRole(Guid RoleById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var DeleteRole = await _SD_NemoDbContext.Roles.FirstOrDefaultAsync(x => x.RoleID == RoleById);
            var result = _SD_NemoDbContext.Roles.Remove(DeleteRole);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //..........................x......................................................x........................................x



        public async Task<EmployeeRole> CreateEmployeeRole(EmployeeRole employeeRole)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeRole);
            _SD_NemoDbContext.SaveChanges();
            return employeeRole;
        }

        //public List<EmployeeRole> EmployeeRoleList()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeRoles.Include(R => R.Role)
        //        .ToList();


        //}

        public List<EmployeeRole> EmployeeRoleList(string Email)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.EmployeeRoles.Include(r => r.Role)
                .Where(x => x.Email == Email).ToList();
            return result;


        }


        public async Task<EmployeeRole> EmployeeRoleById(int EmployeeRoleById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.EmployeeRoles.FirstOrDefaultAsync(x => x.Email == EmployeeRoleById.ToString());

            return result;

        }
        public async Task<EmployeeRole> EmployeeRoleUpdate(EmployeeRole roleMaster)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(roleMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return roleMaster;
        }

        public async Task<bool> DeleteEmployeeRole(Guid EmployeeRoleById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var RoleToDelet = await _SD_NemoDbContext.EmployeeRoles.FirstOrDefaultAsync(x => x.RoleID == EmployeeRoleById);
            var result = _SD_NemoDbContext.EmployeeRoles.Remove(RoleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        ////MenuRoleMapping..........................x.........................................x...................................................x............................x

        public async Task<MenuRoleMapping> CreateMenuRoleMapping(MenuRoleMapping menuRoleMapping)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(menuRoleMapping);
            _SD_NemoDbContext.SaveChanges();
            return menuRoleMapping;
        }

        public List<MenuRoleMapping> MenuMasterRoleMappingList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.MenuRoleMappings.Include(r => r.MenuMaster).Include(r => r.RoleMaster)
                .ToList();
        }

        public List<MenuRoleMapping> MenuMasterRoleMappingListbyRoleID(Guid RoleId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.MenuRoleMappings.Include(r => r.MenuMaster).Include(r => r.RoleMaster)
                .Where(x => x.RoleID == RoleId).ToList();
            return result;


        }



        public async Task<MenuRoleMapping> MenuMasterRoleMappingById(Guid MenuRoleMappingId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.MenuRoleMappings.Include(r => r.MenuMaster).Include(r => r.RoleMaster)
                .FirstOrDefaultAsync(x => x.MenuRoleMappingId == MenuRoleMappingId);

            return result;

        }

        //public async Task<MenuRoleMapping> MenuMasterRoleMappingUpdate(MenuRoleMapping menuRoleMapping)
        //{
        //    _SD_NemoDbContext.Entry(menuRoleMapping).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return menuRoleMapping;
        //}


        // Delete previous menu mappings for the given RoleID
        public async Task DeleteMenuMasterRoleMappingByRoleID(Guid? roleId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var existingMappings = _SD_NemoDbContext.MenuRoleMappings.Where(m => m.RoleID == roleId).ToList();
            _SD_NemoDbContext.MenuRoleMappings.RemoveRange(existingMappings);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        // Add new menu mappings
        public async Task AddMenuMasterRoleMappings(List<MenuRoleMapping> menuRoleMappings)
        {
            using var _SD_NemoDbContext = GetDbContext();
            await _SD_NemoDbContext.MenuRoleMappings.AddRangeAsync(menuRoleMappings);
            await _SD_NemoDbContext.SaveChangesAsync();
        }







        //public async Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId)
        //{
        //    var menuToDelet = await _SD_NemoDbContext.MenuRoleMappings.FirstOrDefaultAsync(x => x.MenuRoleMappingId == MenuRoleMappingId);
        //    var result = _SD_NemoDbContext.MenuRoleMappings.Remove(menuToDelet);
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return true;
        //}

        public async Task<bool> DeleteMenuMasterRoleMapping(Guid roleId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var existingMappings = _SD_NemoDbContext.MenuRoleMappings.Where(m => m.RoleID == roleId).ToList();
            _SD_NemoDbContext.MenuRoleMappings.RemoveRange(existingMappings);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
