using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class UtilityFinancialYear_DL: IUtilityFinancialYear_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public UtilityFinancialYear_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<UtilityFinancialYear> CreateUtilityFinancialYear(UtilityFinancialYear utilityFinancialYear)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(utilityFinancialYear);
            _SD_NemoDbContext.SaveChanges();
            return utilityFinancialYear;
        }

        public List<UtilityFinancialYear> UtilityFinancialYeartList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.UtilityFinancialYears.ToList();
        }

        public async Task<UtilityFinancialYear> UtilityFinancialYearById(Guid guidutilityFinancialYear)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var utilityFinancialYear = await _SD_NemoDbContext.UtilityFinancialYears.FindAsync(guidutilityFinancialYear);

            return utilityFinancialYear;

        }
        public async Task<UtilityFinancialYear> UtilityFinancialYearUpdate(UtilityFinancialYear utilityFinancialYear)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(utilityFinancialYear).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return utilityFinancialYear;
        }

        public async Task<bool> DeleteUtilityFinancialYear(Guid guidutilityFinancialYear)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var DeleteUtilityFinancialYearToDelet = await _SD_NemoDbContext.UtilityFinancialYears.FirstOrDefaultAsync(x => x.UtilityFinancialYearId == guidutilityFinancialYear);
            var result = _SD_NemoDbContext.UtilityFinancialYears.Remove(DeleteUtilityFinancialYearToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
