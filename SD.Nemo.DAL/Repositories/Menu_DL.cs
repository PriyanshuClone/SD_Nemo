using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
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
    public class Menu_DL : IMenu_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public Menu_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<MenuMaster> CreateMenuMaster(MenuMaster menuMaster)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(menuMaster);
            _SD_NemoDbContext.SaveChanges();
            return menuMaster;
        }

        public List<MenuMaster> MenuMasterList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.MenuMasters.Include(p => p.MenuParent)
                .ToList();
            return result;
        }

        public async Task<MenuMaster> MenuMasterById(Guid MenuById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.MenuMasters.Include(p =>  p.MenuParent)
                .FirstOrDefaultAsync(x => x.MenuID == MenuById);

            return result;

        }
        public async Task<MenuMaster> MenuMasterUpdate(MenuMaster menuMaster)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(menuMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return menuMaster;
        }

        public async Task<bool> DeleteMenuMaster(Guid MenuById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var menuToDelet = await _SD_NemoDbContext.MenuMasters.FirstOrDefaultAsync(x => x.MenuID == MenuById);
            var result = _SD_NemoDbContext.MenuMasters.Remove(menuToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
