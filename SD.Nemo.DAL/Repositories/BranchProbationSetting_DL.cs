using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class BranchProbationSetting_DL: IBranchProbationSetting_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public BranchProbationSetting_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public async Task<IEnumerable<BranchProbationSetting>> GetAllBranchProbationSettingAsync()
        {
            return await _SD_NemoDbContext.BranchProbationSettings
                   .Include(x => x.CompanyBranch)
                   .ToListAsync();
        }

        public async Task<BranchProbationSetting?> GetBranchProbationSettingByIdAsync(Guid id)
        {
            return await _SD_NemoDbContext.BranchProbationSettings
                   .Include(x => x.CompanyBranch)
                   .FirstOrDefaultAsync(x => x.BranchProbationSettingId == id);
        }

        public async Task<BranchProbationSetting> AddBranchProbationSettingAsync(BranchProbationSetting entity)
        {
            _SD_NemoDbContext.BranchProbationSettings.Add(entity);
            await _SD_NemoDbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<BranchProbationSetting> UpdateBranchProbationSettingAsync(BranchProbationSetting entity)
        {
            _SD_NemoDbContext.BranchProbationSettings.Update(entity);
            await _SD_NemoDbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteBranchProbationSettingAsync(Guid id)
        {
            var entity = await _SD_NemoDbContext.BranchProbationSettings.FindAsync(id);
            if (entity == null) return false;

            _SD_NemoDbContext.BranchProbationSettings.Remove(entity);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
