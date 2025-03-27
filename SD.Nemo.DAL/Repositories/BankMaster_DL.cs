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
    public class BankMaster_DL : IBankMaster_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly ILogger<BankMaster_DL> _logger;
        public BankMaster_DL(ITenantDbContextFactory dbContextFactory, ILogger<BankMaster_DL> logger)
        {
            _dbContextFactory = dbContextFactory;
            _logger = logger;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<BankMaster> CreateBankMaster(BankMaster bankMaster)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CreateBankMaster in DAl start here..");
            var result = await _SD_NemoDbContext.AddAsync(bankMaster);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreateBankMaster in DAl end here..");

            return bankMaster;
        }

        public List<BankMaster> BankMasterList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("BankMasterList in DAl start here..");

            var result = _SD_NemoDbContext;

            _logger.LogInformation("BankMasterList in DAl end here..");

            return result.BankMasters.Include(C => C.Country).Include(S => S.State).Include(t => t.City).Include(C =>C.Currency)
                .ToList();


        }

        public async Task<BankMaster> BankMasterById(Guid BankMasterId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("BankMasterId in DAl start here..");


            var bank = await _SD_NemoDbContext.BankMasters.Include(C => C.Country).Include(S => S.State).Include(t => t.City).Include(C => C.Currency)
               .FirstOrDefaultAsync(x => x.BankMasterId == BankMasterId);

            _logger.LogInformation("BankMasterId in DAl end here..");

            return bank;

        }
        public async Task<BankMaster> UpdateBankMaster(BankMaster bank)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("UpdateBankMaster in DAl start here..");

            _SD_NemoDbContext.Entry(bank).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("UpdateBankMaster in DAl end here..");

            return bank;
        }

        public async Task<bool> DeleteBankMaster(Guid BankMasterId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("DeleteBankMaster in DAl start here..");

            var BankToDelet = await _SD_NemoDbContext.BankMasters.FirstOrDefaultAsync(x => x.BankMasterId == BankMasterId);
            var result = _SD_NemoDbContext.BankMasters.Remove(BankToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeleteBankMaster in DAl end here..");

            return true;
        }
    }
}
