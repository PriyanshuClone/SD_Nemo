using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ICurrency_BL
    {

        Task<CurrencyResponse> CreateCurrency(CurrencyDto UserForCurrencyDto);

        List<CurrencyDto> CurrencyList();

        Task<CurrencyDto> CurrencyById(Guid guidCurrencyId);

        Task<CurrencyResponse> CurrencyUpdate(CurrencyDto UserForCurrencyDto);

        Task<bool> DeleteCurrency(Guid guidCurrencyId);


    }
}
