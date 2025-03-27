using Microsoft.EntityFrameworkCore;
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
    public class PayHeadCalculation_DL : IPayHeadCalculation_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public PayHeadCalculation_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();

        public async Task<PayHeadCalculation> CreatePayHeadCalculation(PayHeadCalculation payHeadCalculationsList)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadCalculationsList);
            _SD_NemoDbContext.SaveChanges();

            return payHeadCalculationsList;
        }

        public async Task<PayHeadCalculation> CreatePayHeadOnUpdate(PayHeadCalculation payHeadCalculationsList)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadCalculationsList);
                _SD_NemoDbContext.SaveChanges();

                return payHeadCalculationsList;
        }

        public async Task<PayHeadCalculation> PayHeadCommanUpdate(PayHeadCalculation payHeadCalculations)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHeadCalculations).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
                return payHeadCalculations;


        }

    }
}
