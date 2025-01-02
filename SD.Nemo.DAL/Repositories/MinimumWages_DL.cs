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

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public MinimumWages_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<MinimumWagesCategory> CreateMinimumWagesCategory(MinimumWagesCategory minimumWagesCategory)
        {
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
            var result = _SD_NemoDbContext;
            return result.MinimumWagesCategories.ToList();
        }

        public async Task<MinimumWagesCategory> MinimumWagesCategoryById(Guid guidMinimumWagesCategoryById)
        {

            var minimumWagesCategory = await _SD_NemoDbContext.MinimumWagesCategories.FindAsync(guidMinimumWagesCategoryById);
          
            return minimumWagesCategory;

        }
        public async Task<MinimumWagesCategory> MinimumWagesCategoryUpdate(MinimumWagesCategory minimumWagesCategory)
        {
            _SD_NemoDbContext.Entry(minimumWagesCategory).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return minimumWagesCategory;
        }

        public async Task<bool> DeleteMinimumWagesCategory(Guid guidMinimumWagesCategoryById)
        {
            var minimumWagesCategoryoDelet = await _SD_NemoDbContext.MinimumWagesCategories.FirstOrDefaultAsync(x => x.Id == guidMinimumWagesCategoryById);
            var result = _SD_NemoDbContext.MinimumWagesCategories.Remove(minimumWagesCategoryoDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        ////MinimumWages............................x.........................x............................x..........................x...................x...............................x..................x


        public async Task<MinimumWages> CreateMinimumWages(MinimumWages minimumWages)
        {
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
            var result = _SD_NemoDbContext;
            return result.MinimumWages.Include(M => M.minimumWagesCategory).Include(l => l.location)
                .ToList();
        }

        public async Task<MinimumWages> MinimumWagesById(Guid guidMinimumWagesById)
        {

            var MinimumWages = await _SD_NemoDbContext.MinimumWages.Include(M => M.minimumWagesCategory).Include(l => l.location)
            .FirstOrDefaultAsync(x => x.Id == guidMinimumWagesById);
            return MinimumWages;

        }
        public async Task<MinimumWages> MinimumWagesUpdate(MinimumWages minimumWages)
        {
            _SD_NemoDbContext.Entry(minimumWages).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return minimumWages;
        }

        public async Task<bool> DeleteMinimumWages(Guid guidMinimumWagesById)
        {
            var minimumWagesToDelet = await _SD_NemoDbContext.MinimumWages.FirstOrDefaultAsync(x => x.Id == guidMinimumWagesById);
            var result = _SD_NemoDbContext.MinimumWages.Remove(minimumWagesToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




    }
}
