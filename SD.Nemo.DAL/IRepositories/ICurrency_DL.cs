using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ICurrency_DL
    {

        Task<Currency> CreateCurrency(Currency currency);
        List<Currency> CurrencyList();
        Task<Currency> CurrencyById(Guid guidCurrencyId);

        Task<Currency> CurrencyUpdate(Currency currency);

        Task<bool> DeleteCurrency(Guid guidCurrencyId);


    }
}
