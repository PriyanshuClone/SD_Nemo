using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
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
        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly ILogger<PayHead_DL> _logger;
        public PayHead_DL(ITenantDbContextFactory dbContextFactory, ILogger<PayHead_DL> logger)
        {
            _dbContextFactory = dbContextFactory;
            _logger = logger;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<PayHead> CreatePayHeadCommon(PayHead payHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHead);
            _SD_NemoDbContext.SaveChanges();
            return payHead;
        }

        public async Task<PayHead> PayHeadCommanUpdate(PayHead payHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHead;
        }

        public async Task<List<PayHead>> PayHeadCommanById(Guid guidPayHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.PayHeads.Where(x => x.PayHeadId == guidPayHeadId)
                 .AsNoTracking()
                .Include(G => G.PayHeadGroup)
                 .Include(ph => ph.PayHeadDetails).ThenInclude(S => S.PayHeadSlabs).ThenInclude(M => M.PayHeadSlabMappings).ThenInclude(H => H.PayHead)
                .Include(D => D.PayHeadDetails).ThenInclude(P => P.PayHeadCalculations).ThenInclude(G => G.PayHead).ThenInclude(Ph => Ph.PayHeadGroup).ToList();
            return result;

        }

    }

    }

