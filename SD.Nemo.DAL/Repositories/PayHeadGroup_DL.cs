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
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public PayHeadGroup_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<PayHeadGroup> CreatePayheadGroupComman(PayHeadGroup payHeadGroup)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadGroup);
            _SD_NemoDbContext.SaveChanges();
            return payHeadGroup;
        }
    }
}
