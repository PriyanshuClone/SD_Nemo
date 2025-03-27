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
    public class MinimumWages_DL : IMinimumWages_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public MinimumWages_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<MinimumWagesCategory> CreateMinimumWagesCategory(MinimumWagesCategory minimumWagesCategory)
        {
            using var _SD_NemoDbContext = GetDbContext();
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(minimumWagesCategory);
                _SD_NemoDbContext.SaveChanges();
                return minimumWagesCategory;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public List<MinimumWagesCategory> MinimumWagesCategoryList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.MinimumWagesCategories.ToList();
        }

        public async Task<MinimumWagesCategory> MinimumWagesCategoryById(Guid guidMinimumWagesCategoryById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var minimumWagesCategory = await _SD_NemoDbContext.MinimumWagesCategories.FindAsync(guidMinimumWagesCategoryById);
          
            return minimumWagesCategory;

        }
        public async Task<MinimumWagesCategory> MinimumWagesCategoryUpdate(MinimumWagesCategory minimumWagesCategory)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(minimumWagesCategory).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return minimumWagesCategory;
        }

        public async Task<bool> DeleteMinimumWagesCategory(Guid guidMinimumWagesCategoryById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var minimumWagesCategoryoDelet = await _SD_NemoDbContext.MinimumWagesCategories.FirstOrDefaultAsync(x => x.Id == guidMinimumWagesCategoryById);
            var result = _SD_NemoDbContext.MinimumWagesCategories.Remove(minimumWagesCategoryoDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        ////MinimumWages............................x.........................x............................x..........................x...................x...............................x..................x

        public async Task<MinimumWages> CreateMinimumWages(MinimumWages minimumWages)
        {
            using var _SD_NemoDbContext = GetDbContext();
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(minimumWages);
                _SD_NemoDbContext.SaveChanges();
                return minimumWages;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public List<MinimumWages> MinimumWagesList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.MinimumWages.Include(M => M.minimumWagesCategory).Include(l => l.location)
                .ToList();
        }

        public async Task<MinimumWages> MinimumWagesById(Guid guidMinimumWagesById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var MinimumWages = await _SD_NemoDbContext.MinimumWages.Include(M => M.minimumWagesCategory).Include(l => l.location)
            .FirstOrDefaultAsync(x => x.Id == guidMinimumWagesById);
            return MinimumWages;

        }
        public async Task<MinimumWages> MinimumWagesUpdate(MinimumWages minimumWages)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(minimumWages).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return minimumWages;
        }

        public async Task<bool> DeleteMinimumWages(Guid guidMinimumWagesById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var minimumWagesToDelet = await _SD_NemoDbContext.MinimumWages.FirstOrDefaultAsync(x => x.Id == guidMinimumWagesById);
            var result = _SD_NemoDbContext.MinimumWages.Remove(minimumWagesToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
