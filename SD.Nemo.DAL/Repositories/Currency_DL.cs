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
    public class Currency_DL : ICurrency_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Currency_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<Currency> CreateCurrency(Currency currency)
        {
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(currency);
                _SD_NemoDbContext.SaveChanges();
                return currency;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public List<Currency> CurrencyList()
        {
            var result = _SD_NemoDbContext;
            return result.Currencies.ToList();
        }

        public async Task<Currency> CurrencyById(Guid guidCurrencyId)
        {

            var CurrencyGroup = await _SD_NemoDbContext.Currencies.FindAsync(guidCurrencyId);

            return CurrencyGroup;

        }
        public async Task<Currency> CurrencyUpdate(Currency currency)
        {
            _SD_NemoDbContext.Entry(currency).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return currency;
        }

        public async Task<bool> DeleteCurrency(Guid guidCurrencyId)
        {
            var CurrencyGroupToDelet = await _SD_NemoDbContext.Currencies.FirstOrDefaultAsync(x => x.Id == guidCurrencyId);
            var result = _SD_NemoDbContext.Currencies.Remove(CurrencyGroupToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



    }
}
