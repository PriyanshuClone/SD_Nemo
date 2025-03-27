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
    public class PayHeadGroupMapping_DL : IPayHeadGroupMapping_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public PayHeadGroupMapping_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<PayHeadGroupMapping> CreatePayheadGroupComman(PayHeadGroupMapping payHeadGroupMapping)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadGroupMapping);
            _SD_NemoDbContext.SaveChanges();
            return payHeadGroupMapping;
        }
    }
}
