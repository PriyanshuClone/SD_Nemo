using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
    public class PayHead_DL : IPayHead_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<PayHead_DL> _logger;
        public PayHead_DL(SD_NemoDbContext SD_NemoDbContext, ILogger<PayHead_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _logger = logger;
        }
        public async Task<PayHead> CreatePayHeadCommon(PayHead payHead)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHead);
            _SD_NemoDbContext.SaveChanges();
            return payHead;
        }

        public async Task<PayHead> PayHeadCommanUpdate(PayHead payHead)
        {
            _SD_NemoDbContext.Entry(payHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHead;
        }

        public async Task<List<PayHead>> PayHeadCommanById(Guid guidPayHeadId)
        {
            var result = _SD_NemoDbContext.PayHeads.Where(x => x.PayHeadId == guidPayHeadId)
                 .AsNoTracking()
                .Include(G => G.PayHeadGroup)
                    .ThenInclude(pg => pg.PayHeadGroupMappings)
                        .ThenInclude(gm => gm.companyBranch)
                 .Include(ph => ph.PayHeadDetails).ThenInclude(S => S.PayHeadSlabs).ThenInclude(M => M.PayHeadSlabMappings).ThenInclude(H => H.PayHead)
                .Include(D => D.PayHeadDetails).ThenInclude(P => P.PayHeadCalculations).ThenInclude(G => G.PayHead).ThenInclude(Ph => Ph.PayHeadGroup).ToList();
            return result;

        }



        public async Task<ESICalculationMonthLimit> CreateESICalculationMonthLimit(ESICalculationMonthLimit eSICalculationMonthLimit)
        {
            await _SD_NemoDbContext.ESICalculationMonthLimits.AddAsync(eSICalculationMonthLimit);
            await _SD_NemoDbContext.SaveChangesAsync();
            return eSICalculationMonthLimit;
        }

        public List<ESICalculationMonthLimit> ESICalculationMonthLimitList()
        {
            return _SD_NemoDbContext.ESICalculationMonthLimits.ToList();
        }

        public async Task<ESICalculationMonthLimit> ESICalculationMonthLimitListById(Guid ESICalculationMonthLimitID)
        {
            return await _SD_NemoDbContext.ESICalculationMonthLimits.FindAsync(ESICalculationMonthLimitID);
        }

        public async Task<ESICalculationMonthLimit> ESICalculationMonthLimitUpdate(ESICalculationMonthLimit eSICalculationMonthLimit)
        {
            _SD_NemoDbContext.Entry(eSICalculationMonthLimit).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return eSICalculationMonthLimit;
        }








    }

}

