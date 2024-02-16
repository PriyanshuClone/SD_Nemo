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
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public UtilityFinancialYear_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<UtilityFinancialYear> CreateUtilityFinancialYear(UtilityFinancialYear utilityFinancialYear)
        {
            var result = await _SD_NemoDbContext.AddAsync(utilityFinancialYear);
            _SD_NemoDbContext.SaveChanges();
            return utilityFinancialYear;
        }

        public List<UtilityFinancialYear> UtilityFinancialYeartList()
        {
            var result = _SD_NemoDbContext;
            return result.UtilityFinancialYears.ToList();
        }

        public async Task<UtilityFinancialYear> UtilityFinancialYearById(Guid guidutilityFinancialYear)
        {

            var utilityFinancialYear = await _SD_NemoDbContext.UtilityFinancialYears.FindAsync(guidutilityFinancialYear);

            return utilityFinancialYear;

        }
        public async Task<UtilityFinancialYear> UtilityFinancialYearUpdate(UtilityFinancialYear utilityFinancialYear)
        {
            _SD_NemoDbContext.Entry(utilityFinancialYear).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return utilityFinancialYear;
        }

        public async Task<bool> DeleteUtilityFinancialYear(Guid guidutilityFinancialYear)
        {
            var DeleteUtilityFinancialYearToDelet = await _SD_NemoDbContext.UtilityFinancialYears.FirstOrDefaultAsync(x => x.UtilityFinancialYearId == guidutilityFinancialYear);
            var result = _SD_NemoDbContext.UtilityFinancialYears.Remove(DeleteUtilityFinancialYearToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
