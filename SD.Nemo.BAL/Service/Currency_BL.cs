using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Currency_BL : ICurrency_BL
    {


        private readonly ICurrency_DL _Currency_DL;
        private readonly IMapper _mapper;


        public Currency_BL(ICurrency_DL Currency_DL, IMapper mapper)
        {
            _Currency_DL = Currency_DL;
            _mapper = mapper;
        }

        public async Task<CurrencyResponse> CreateCurrency(CurrencyDto obj_CurrencyDto)
        {
            CurrencyResponse currencyResponse = new CurrencyResponse();
            try
            {
                var currency = _mapper.Map<Currency>(obj_CurrencyDto);
                var result = await _Currency_DL.CreateCurrency(currency);

                if (result != null)
                {
                    currencyResponse.IsSuccessfulCurrencyResponse = true;
                }


            }
            catch (Exception ex)
            {
                currencyResponse.IsSuccessfulCurrencyResponse = false;
                currencyResponse.Errors = new string[] { ex.Message.ToString() };
                // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }
            return currencyResponse;
        }

        public List<CurrencyDto> CurrencyList()
        {
            List<Currency> Currencyfromdb = _Currency_DL.CurrencyList();
            List<CurrencyDto> currencyDtos = _mapper.Map<List<CurrencyDto>>(Currencyfromdb);
            return currencyDtos;
        }

        public async Task<CurrencyDto> CurrencyById(Guid guidCurrencyId)
        {
            var currencyDto = await _Currency_DL.CurrencyById(guidCurrencyId);
            CurrencyDto currencyDto1 = _mapper.Map<CurrencyDto>(currencyDto);
            return currencyDto1;
        }

        public async Task<CurrencyResponse> CurrencyUpdate(CurrencyDto currencyDto)
        {
            //_companyService_DL.CompanyUpdate = EntityState.Modified;
            Currency currency = _mapper.Map<Currency>(currencyDto);

            var result = await _Currency_DL.CurrencyUpdate(currency);
            CurrencyResponse currencyResponse = new CurrencyResponse();
            if (result != null)
            {
                currencyResponse.IsSuccessfulCurrencyResponse = true;
            }
            else
            {
                currencyResponse.Errors = new List<string>();
            }
            return currencyResponse;
        }

        public async Task<bool> DeleteCurrency(Guid guidCurrencyId)
        {
            var CurrencyDtoToDelet = await _Currency_DL.DeleteCurrency(guidCurrencyId);
            return CurrencyDtoToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }






    }
}
