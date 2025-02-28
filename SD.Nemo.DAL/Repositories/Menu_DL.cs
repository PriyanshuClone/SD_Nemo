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
    public class Menu_DL : IMenu_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Menu_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<MenuMaster> CreateMenuMaster(MenuMaster menuMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(menuMaster);
            _SD_NemoDbContext.SaveChanges();
            return menuMaster;
        }

        public List<MenuMaster> MenuMasterList()
        {
            var result = _SD_NemoDbContext.MenuMasters.Include(p => p.MenuParent)
                .ToList();
            return result;
        }

        public async Task<MenuMaster> MenuMasterById(Guid MenuById)
        {

            var result = await _SD_NemoDbContext.MenuMasters.Include(p =>  p.MenuParent)
                .FirstOrDefaultAsync(x => x.MenuID == MenuById);

            return result;

        }
        public async Task<MenuMaster> MenuMasterUpdate(MenuMaster menuMaster)
        {
            _SD_NemoDbContext.Entry(menuMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return menuMaster;
        }

        public async Task<bool> DeleteMenuMaster(Guid MenuById)
        {
            var menuToDelet = await _SD_NemoDbContext.MenuMasters.FirstOrDefaultAsync(x => x.MenuID == MenuById);
            var result = _SD_NemoDbContext.MenuMasters.Remove(menuToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



    }
}
