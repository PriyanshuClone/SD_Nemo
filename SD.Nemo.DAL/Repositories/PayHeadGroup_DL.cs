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
    public class PayHeadGroup_DL: IPayHeadGroup_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public PayHeadGroup_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<PayHeadGroup> CreatePayheadGroupComman(PayHeadGroup payHeadGroup)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadGroup);
            _SD_NemoDbContext.SaveChanges();
            return payHeadGroup;
        }
    }
}
