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
    public class PayHeadTemplateDetail_DL : IPayHeadTemplateDetail_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public PayHeadTemplateDetail_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<PayHeadTemplateDetail> CreatePayRollComman(PayHeadTemplateDetail payHeadTemplateDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplateDetail);
            _SD_NemoDbContext.SaveChanges();
            return payHeadTemplateDetail;
        }
    }
}
