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
    public class TaxSandBox_DL : ITaxSandBox_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public TaxSandBox_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public async Task SaveRequestAsync(SandBoxAPIRequest request)
        {
            await _SD_NemoDbContext.SandBoxAPIRequests.AddAsync(request);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task SaveResponseAsync(SandBoxAPIResponse response)
        {
            await _SD_NemoDbContext.SandBoxAPIResponses.AddAsync(response);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task<TenantTDSSubscription?> GetByBranchAndMonthAsync(Guid branchId, int month, int year)
        {
            return await _SD_NemoDbContext.TenantTDSSubscriptions
                .FirstOrDefaultAsync(x => x.BranchID == branchId && x.Month == month && x.Year == year);
        }

        public async Task InsertAsync(TenantTDSSubscription entity)
        {
            await _SD_NemoDbContext.TenantTDSSubscriptions.AddAsync(entity);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(TenantTDSSubscription entity)
        {
            _SD_NemoDbContext.TenantTDSSubscriptions.Update(entity);
            await _SD_NemoDbContext.SaveChangesAsync();
        }


    }
}
