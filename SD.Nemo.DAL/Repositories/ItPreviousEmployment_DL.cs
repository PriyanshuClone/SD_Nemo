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
    public class ItPreviousEmployment_DL : IItPreviousEmployment_DL

    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public ItPreviousEmployment_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<ItPreviousEmployment> CreateItPreviousEmployment(ItPreviousEmployment itPreviousEmployment)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(itPreviousEmployment);
            _SD_NemoDbContext.SaveChanges();
            return itPreviousEmployment;
        }

        public List<ItPreviousEmployment> ItPreviousEmploymentList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItPreviousEmployments.Include(U => U.UtilityFinancialYear).ToList();
        }


        public List<ItPreviousEmployment> ItPreviousEmploymentListByEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itPreviousEmployment = _SD_NemoDbContext.ItPreviousEmployments.Include(U => U.UtilityFinancialYear).Where(x => x.EmployeeId == EmployeeId).ToList();
            return itPreviousEmployment;
        }


        public async Task<ItPreviousEmployment> ItPreviousEmploymentById(Guid guidItPreviousEmployment)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itPreviousEmployment = await _SD_NemoDbContext.ItPreviousEmployments.Include(U => U.UtilityFinancialYear).FirstOrDefaultAsync(x => x.Id == guidItPreviousEmployment);

            return itPreviousEmployment;

        }
        public async Task<ItPreviousEmployment> ItPreviousEmploymentUpdate(ItPreviousEmployment itPreviousEmployment)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(itPreviousEmployment).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return itPreviousEmployment;
        }

        public async Task<bool> DeleteItPreviousEmployment(Guid guidItPreviousEmployment)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itPreviousEmploymentToDelet = await _SD_NemoDbContext.ItPreviousEmployments.FirstOrDefaultAsync(x => x.Id == guidItPreviousEmployment);
            var result = _SD_NemoDbContext.ItPreviousEmployments.Remove(itPreviousEmploymentToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
