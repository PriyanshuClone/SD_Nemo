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
    }
}
