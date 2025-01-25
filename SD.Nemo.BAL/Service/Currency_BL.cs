using AutoMapper;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<Currency_BL> _logger;


        public Currency_BL(ICurrency_DL Currency_DL, IMapper mapper, ILogger<Currency_BL> logger)
        {
            _Currency_DL = Currency_DL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CurrencyResponse> CreateCurrency(CurrencyDto obj_CurrencyDto)
        {

            _logger.LogInformation("CreateCurrency in Businesslayer with Request {CurrencyDto}", obj_CurrencyDto);
            CurrencyResponse currencyResponse = new CurrencyResponse();
            try
            {
                var currency = _mapper.Map<Currency>(obj_CurrencyDto);

                _logger.LogInformation("_Currency_DL.CreateCurrency start here..");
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
            _logger.LogInformation("CreateCurrency in BAL with Response {currencyResponse}", currencyResponse);
            return currencyResponse;
        }

        public List<CurrencyDto> CurrencyList()
        {
            _logger.LogInformation(" CurrencyList in Bl start here..");
            List<Currency> Currencyfromdb = _Currency_DL.CurrencyList();

            List<CurrencyDto> currencyDtos = _mapper.Map<List<CurrencyDto>>(Currencyfromdb);
            _logger.LogInformation(" CurrencyList in BAl end here..{currencyDtos}", currencyDtos);
            return currencyDtos;
        }

        public async Task<CurrencyDto> CurrencyById(Guid guidCurrencyId)
        {
            _logger.LogInformation("CurrencyById in BAl start here with request {guidCurrencyId}", guidCurrencyId);

            _logger.LogInformation("_Currency_DL.CurrencyById start here..");
            var currencyDto = await _Currency_DL.CurrencyById(guidCurrencyId);


            CurrencyDto currencyDto1 = _mapper.Map<CurrencyDto>(currencyDto);
            _logger.LogInformation("CurrencyById in BAl end here with request {currencyDto1}", currencyDto1);
            return currencyDto1;
        }

        public async Task<CurrencyResponse> CurrencyUpdate(CurrencyDto currencyDto)
        {
            _logger.LogInformation("CurrencyUpdate in BAL start here..{CurrencyDto}",currencyDto);
            //_companyService_DL.CompanyUpdate = EntityState.Modified;
            Currency currency = _mapper.Map<Currency>(currencyDto);


            _logger.LogInformation(" _Currency_DL.CurrencyUpdate start here..");
            var result = await _Currency_DL.CurrencyUpdate(currency);

            CurrencyResponse currencyResponse = new CurrencyResponse();
            if (result != null)
            {
                currencyResponse.IsSuccessfulCurrencyResponse = true;
                _logger.LogInformation("CurrencyUpdate successful. Response: {CurrencyResponse}", currencyResponse);
            }
            else
            {
                _logger.LogError("Currency update failed due to unexpected error.");
                currencyResponse.Errors = new List<string>();
            }

            _logger.LogInformation("CurrencyUpdate in BAL end here..{currencyResponse}", currencyResponse);
            return currencyResponse;
        }

        public async Task<bool> DeleteCurrency(Guid guidCurrencyId)
        {
            _logger.LogInformation("DeleteCurrency in BAL with Request {guidCurrencyId}", guidCurrencyId);

            _logger.LogInformation(" _Currency_DL.DeleteCurrency start here..");
            var CurrencyDtoToDelet = await _Currency_DL.DeleteCurrency(guidCurrencyId);

            _logger.LogInformation("DeleteCurrency in BAL  with Response{CurrencyDtoToDelet}", CurrencyDtoToDelet);

            return CurrencyDtoToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }






    }
}
