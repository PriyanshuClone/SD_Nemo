using AutoMapper;
using Microsoft.Extensions.Logging;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class BankMaster_BL : IBankMaster_BL
    {
        private readonly IBankMaster_DL _BankMaster_DL;
        private readonly IMapper _mapper;
        private readonly ILogger<BankMaster_BL> _logger;



        public BankMaster_BL(IBankMaster_DL bankMaster_DL, IMapper mapper, ILogger<BankMaster_BL> logger)
        {
            _BankMaster_DL = bankMaster_DL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<EmployeeBankDetailResponseDto> CreateBankMaster(BankMasterDto obj_BankMasterDto)
        {
            _logger.LogInformation("CreateBankMaster in BAl start here with Request{BankMasterDto}", obj_BankMasterDto);
            var bank = _mapper.Map<BankMaster>(obj_BankMasterDto);
            var result = await _BankMaster_DL.CreateBankMaster(bank);
            EmployeeBankDetailResponseDto bankDetailResponseDto = new EmployeeBankDetailResponseDto();
            if (result != null)
            {
                bankDetailResponseDto.IsSuccessfulEmployeeBankDetail = true;
            }
            else
            {
                _logger.LogError("failed to create data {bankDetailResponseDto.Errors}", bankDetailResponseDto.Errors);
                bankDetailResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("CreateBankMaster in BAl end here with Request{bankDetailResponseDto}", bankDetailResponseDto);
            return bankDetailResponseDto;

        }

        public List<BankMasterFieldResponseDto> BankMasterList()
        {
            _logger.LogInformation("BankMasterList in BAl start here..");
            List<BankMaster> Bankfromdb = _BankMaster_DL.BankMasterList();
            List<BankMasterFieldResponseDto> bankMasterDtos = _mapper.Map<List<BankMasterFieldResponseDto>>(Bankfromdb);
            _logger.LogInformation("BankMasterList in BAl end here with response{bankMasterDtos}", bankMasterDtos);

            return bankMasterDtos;
        }

        public async Task<BankMasterFieldResponseDto> BankMasterById(Guid BankMasterId)
        {
            _logger.LogInformation("BankMasterId in BL start here.with Request{BankMasterId}", BankMasterId);
            var Bankrequest = await _BankMaster_DL.BankMasterById(BankMasterId);
            BankMasterFieldResponseDto bankMasterDto = _mapper.Map<BankMasterFieldResponseDto>(Bankrequest);
            _logger.LogInformation("BankMasterId in BL end here.with Response{bankMasterDto}", bankMasterDto);

            return bankMasterDto;
        }

        public async Task<EmployeeBankDetailResponseDto> UpdateBankMaster(BankMasterDto bankMasterDto)
        {

            _logger.LogInformation("bankMasterDto in BL start here.with Request{bankMasterDto}", bankMasterDto);

            BankMaster bankMaster = _mapper.Map<BankMaster>(bankMasterDto);

            var result = await _BankMaster_DL.UpdateBankMaster(bankMaster);
            EmployeeBankDetailResponseDto bankDetailResponseDto = new EmployeeBankDetailResponseDto();
            if (result != null)
            {
                bankDetailResponseDto.IsSuccessfulEmployeeBankDetail = true;
            }
            else
            {
                _logger.LogError("failed to fetch update data{bankDetailResponseDto.Errors}", bankDetailResponseDto.Errors);
                bankDetailResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("bankMasterDto in BL end here.with Request{bankDetailResponseDto}", bankDetailResponseDto);

            return bankDetailResponseDto;
        }

        public async Task<bool> DeleteBankMaster(Guid BankMasterId)
        {
            _logger.LogInformation("DeleteBankMaster in BAl start here with Request{BankMasterId}", BankMasterId);
            var bankToDelet = await _BankMaster_DL.DeleteBankMaster(BankMasterId);

            _logger.LogInformation("DeleteBankMaster in BAl end here with Request{DeleteBankMaster}", bankToDelet);

            return bankToDelet != null;

        }
        //Annual Component...............x....................x..............................x............................x.............................x................x


        //public async Task<EmployeeBankDetailResponseDto> CreateAnnualComponent(List<AnnualComponentsDto> obj_AnnualComponents)
        //{
        //    foreach (var obj in obj_AnnualComponents)
        //    {
        //        var bank = _mapper.Map<AnnualComponents>(obj);
        //        var result = await _BankMaster_DL.CreateAnnualComponet(bank);
        //    }
        //    EmployeeBankDetailResponseDto bankDetailResponseDto = new EmployeeBankDetailResponseDto();
        //    if (result != null)
        //    {
        //        bankDetailResponseDto.IsSuccessfulEmployeeBankDetail = true;
        //    }
        //    else
        //    {
        //        bankDetailResponseDto.Errors = new List<string>();
        //    }

        //    return bankDetailResponseDto;

        //}

        public async Task<EmployeeBankDetailResponseDto> CreateAnnualComponent(List<AnnualComponentsDto> obj_AnnualComponents)
        {
            var response = new EmployeeBankDetailResponseDto();
            response.Errors = new List<string>();

            var tasks = obj_AnnualComponents.Select(async obj =>
            {

                var bank = _mapper.Map<AnnualComponents>(obj);
                return await _BankMaster_DL.CreateAnnualComponet(bank);


            }).ToList();

            var results = await Task.WhenAll(tasks);

            if (results.Any(r => r != null))
            {
                response.IsSuccessfulEmployeeBankDetail = true;
            }

            return response;
        }





        public List<AnnualComponentsResponseDto> AnnualComponentList()
        {
            List<AnnualComponents> Bankfromdb = _BankMaster_DL.AnnualComponetList();
            List<AnnualComponentsResponseDto> bankMasterDtos = _mapper.Map<List<AnnualComponentsResponseDto>>(Bankfromdb);

            return bankMasterDtos;
        }


        public async Task<bool> DeleteAnnualComponent(Guid AnnualComponentsId)
        {
            var bankToDelet = await _BankMaster_DL.DeleteAnnualComponet(AnnualComponentsId);


            return bankToDelet != null;

        }
        //public async Task<List<EmployeeCtc>> GetEmployeesForAnnualComponent(List<Guid> payHeadIds)
        //{
        //    var result = await _BankMaster_DL.GetEmployeesForAnnualComponnt(payHeadIds);
        //    return result;
        //}

        public async Task<List<EmployeeForAnnualComponentResponseDto>> GetEmployeesForAnnualComponent(List<Guid> payHeadIds)
        {
            return await _BankMaster_DL.GetEmployeesForAnnualComponentAsync(payHeadIds);
        }

        public async Task<List<PayHead>> GetAnnualPayHeadsAsync()
        {
            return await _BankMaster_DL.GetAnnualPayHeadsAsync();
        }


        public async Task<List<AnnualComponentSalaryResponseDto>> GetAnnualComponentsAsync(string monthName, Guid financialYearId)
        {
            return await _BankMaster_DL.GetAnnualComponentsAsync(monthName, financialYearId);
        }

    }
}
