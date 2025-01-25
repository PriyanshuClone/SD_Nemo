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
    public class Currency_DL : ICurrency_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<Currency_DL> _Logger;
        public Currency_DL(SD_NemoDbContext SD_NemoDbContext , ILogger<Currency_DL> Logger )
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _Logger = Logger;
        }
        public async Task<Currency> CreateCurrency(Currency currency)
        {
            _Logger.LogInformation(" CreateCurrency in DAL start here..");
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(currency);
                _SD_NemoDbContext.SaveChanges();
                _Logger.LogInformation("Changes saved to the database successfully.");

                _Logger.LogInformation("CreateCurrency in DAL end here ..");
                return currency;
            }
            catch (Exception exp)
            {
                _Logger.LogError("Error occurred in CreateCurrency: {Message}", exp.Message);
                _Logger.LogInformation("CreateCurrency in DAL end here with exception.");
                throw exp;
            }
        }

        public List<Currency> CurrencyList()
        {
            _Logger.LogInformation(" CurrencyList in DAl start here..");
            var result = _SD_NemoDbContext;
            _Logger.LogInformation(" CurrencyList in DAl end here..");

            return result.Currencies.ToList();
        }

        public async Task<Currency> CurrencyById(Guid guidCurrencyId)
        {

            _Logger.LogInformation(" CurrencyById in Dl start here ..");
            var CurrencyGroup = await _SD_NemoDbContext.Currencies.FindAsync(guidCurrencyId);

            _Logger.LogInformation(" CurrencyById in DL end here ..");
            return CurrencyGroup;

        }
        public async Task<Currency> CurrencyUpdate(Currency currency)
        {
            _Logger.LogInformation(" CurrencyUpdate in Dl start here ..");

            _SD_NemoDbContext.Entry(currency).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _Logger.LogInformation(" CurrencyUpdate in DL end here ..");
            return currency;
        }

        public async Task<bool> DeleteCurrency(Guid guidCurrencyId)
        {
            _Logger.LogInformation("DeleteCurrency in Dl start here ..");

            var CurrencyGroupToDelet = await _SD_NemoDbContext.Currencies.FirstOrDefaultAsync(x => x.Id == guidCurrencyId);
            var result = _SD_NemoDbContext.Currencies.Remove(CurrencyGroupToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _Logger.LogInformation("DeleteCurrency in Dl end here ..");
            return true;
        }



    }
}
