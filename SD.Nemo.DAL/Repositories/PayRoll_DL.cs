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
    public class PayRoll_DL : IPayRoll_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public PayRoll_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<PayHead> CreatePayHead(PayHead payHead)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHead);
            _SD_NemoDbContext.SaveChanges();
            return payHead;
        }

        public List<PayHead> PayHeadList()
        {
            var result = _SD_NemoDbContext;
            return result.PayHeads.ToList();
        }

        public async Task<PayHead> PayHeadById(Guid guidPayHeadId)
        {

            var PayHeaddto = await _SD_NemoDbContext.PayHeads.FindAsync(guidPayHeadId);
           
            return PayHeaddto;

        }
        public async Task<PayHead> PayHeadUpdate(PayHead payHead)
        {
            _SD_NemoDbContext.Entry(payHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHead;
        }

        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {
            var payheadToDelet = await _SD_NemoDbContext.PayHeads.FirstOrDefaultAsync(x => x.Id == guidPayHeadId);
            var result = _SD_NemoDbContext.PayHeads.Remove(payheadToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
