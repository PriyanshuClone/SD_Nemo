using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class IncomeTax_BL : I_IncomeTax_BL
    {
        public readonly I_IncomeTax_DL _incomeTax_DL;
        public readonly IMapper _mapper;

        public IncomeTax_BL(I_IncomeTax_DL incomeTax_DL, IMapper mapper)
        {
            _incomeTax_DL = incomeTax_DL;
            _mapper = mapper;
        }

        // House Rent
        public async Task<ItHouseRentResponseDto> CreateItHouseRent(ItHouseRentRequestDto UserForItHouseRent)
        {
            var tblitHouseRent = _mapper.Map<ItHouseRent>(UserForItHouseRent);
            var result = await _incomeTax_DL.CreateItHouseRent(tblitHouseRent);
            ItHouseRentResponseDto itHouseRentResponseDto = new ItHouseRentResponseDto();
            if (result != null)
            {
                itHouseRentResponseDto.IsSuccessfulItHouseRent = true;
            }
            else
            {
                itHouseRentResponseDto.Errors = new List<string>();
            }
            return itHouseRentResponseDto;
        }

        public List<ItHouseRentRequestDto> ItHouseRentList()
        {
            List<ItHouseRent> itHouseRentfromdb = _incomeTax_DL.ItHouseRentList();
            List<ItHouseRentRequestDto> itHouseRentRequestDto = _mapper.Map<List<ItHouseRentRequestDto>>(itHouseRentfromdb);
            return itHouseRentRequestDto;
        }

        public async Task<ItHouseRentRequestDto> ItHouseRentById(Guid GuidItHouseRentId)
        {
            var itHouseRentRequest = await _incomeTax_DL.ItHouseRentById(GuidItHouseRentId);
            ItHouseRentRequestDto itHouseRentRequestDto = _mapper.Map<ItHouseRentRequestDto>(itHouseRentRequest);
            return itHouseRentRequestDto;
        }

        public async Task<ItHouseRentResponseDto> ItHouseRentUpdate(ItHouseRentRequestDto UserForItHouseRent)
        {
            ItHouseRent itHouseRent = _mapper.Map<ItHouseRent>(UserForItHouseRent);

            var result = await _incomeTax_DL.ItHouseRentUpdate(itHouseRent);
            ItHouseRentResponseDto itHouseRentResponseDto = new ItHouseRentResponseDto();
            if (result != null)
            {
                itHouseRentResponseDto.IsSuccessfulItHouseRent = true;
            }
            else
            {
                itHouseRentResponseDto.Errors = new List<string>();
            }
            return itHouseRentResponseDto;
        }

        public async Task<bool> DeleteItHouseRent(Guid GuidItHouseRentId)
        {
            var itHouseRentToDelete = await _incomeTax_DL.DeleteItHouseRent(GuidItHouseRentId);
            return itHouseRentToDelete != null;
        }

        // Home Loan Repayment
        public async Task<ItHomeLoanRepaymentResponseDto> CreateItHomeLoanRepayment(ItHomeLoanRepaymentRequestDto UserForItHomeLoanRepayment)
        {
            var tblitHomeLoanPayment = _mapper.Map<ItHomeLoanRepayment>(UserForItHomeLoanRepayment);
            var result = await _incomeTax_DL.CreateItHomeLoanRepayment(tblitHomeLoanPayment);
            ItHomeLoanRepaymentResponseDto itHomeLoanRepaymentResponseDto = new ItHomeLoanRepaymentResponseDto();
            if (result != null)
            {
                itHomeLoanRepaymentResponseDto.IsSuccessfulItHomeLoanRepayment = true;
            }
            else
            {
                itHomeLoanRepaymentResponseDto.Errors = new List<string>();
            }
            return itHomeLoanRepaymentResponseDto;
        }

        public List<ItHomeLoanRepaymentRequestDto> ItHomeLoanRepaymentList()
        {
            List<ItHomeLoanRepayment> itHomeLoanRepaymentfromdb = _incomeTax_DL.ItHomeLoanRepaymentList();
            List<ItHomeLoanRepaymentRequestDto> itHomeLoanRepaymentRequestDto = _mapper.Map<List<ItHomeLoanRepaymentRequestDto>>(itHomeLoanRepaymentfromdb);
            return itHomeLoanRepaymentRequestDto;
        }

        public async Task<ItHomeLoanRepaymentRequestDto> ItHomeLoanRepaymentById(Guid GuidItHomeLoanRepaymentId)
        {
            var itHomeLoanRepayment = await _incomeTax_DL.ItHomeLoanRepaymentById(GuidItHomeLoanRepaymentId);
            ItHomeLoanRepaymentRequestDto itHomeLoanRepaymentRequestDto = _mapper.Map<ItHomeLoanRepaymentRequestDto>(itHomeLoanRepayment);
            return itHomeLoanRepaymentRequestDto;
        }

        public async Task<ItHomeLoanRepaymentResponseDto> ItHomeLoanRepaymentUpdate(ItHomeLoanRepaymentRequestDto UserForItHomeLoanRepayment)
        {
            ItHomeLoanRepayment itHomeLoanRepayment = _mapper.Map<ItHomeLoanRepayment>(UserForItHomeLoanRepayment);

            var result = await _incomeTax_DL.ItHomeLoanRepaymentUpdate(itHomeLoanRepayment);
            ItHomeLoanRepaymentResponseDto itHomeLoanRepaymentResponseDto = new ItHomeLoanRepaymentResponseDto();
            if (result != null)
            {
                itHomeLoanRepaymentResponseDto.IsSuccessfulItHomeLoanRepayment = true;
            }
            else
            {
                itHomeLoanRepaymentResponseDto.Errors = new List<string>();
            }
            return itHomeLoanRepaymentResponseDto;
        }

        public async Task<bool> DeleteItHomeLoanRepayment(Guid GuidItHomeLoanRepaymentId)
        {
            var itHomeLoanRepaymentToDelete = await _incomeTax_DL.DeleteItHomeLoanRepayment(GuidItHomeLoanRepaymentId);
            return itHomeLoanRepaymentToDelete != null;
        }

        // Rental Income

        public async Task<ItRentalIncomeResponseDto> CreateItRentalIncome(ItRentalIncomeRequestDto UserForItRentalIncome)
        {
            var tblitRentalIncome = _mapper.Map<ItRentalIncome>(UserForItRentalIncome);
            var result = await _incomeTax_DL.CreateItRentalIncome(tblitRentalIncome);
            ItRentalIncomeResponseDto itRentalIncomeResponseDto = new ItRentalIncomeResponseDto();
            if (result != null)
            {
                itRentalIncomeResponseDto.IsSuccessfulItRentalIncome = true;
            }
            else
            {
                itRentalIncomeResponseDto.Errors = new List<string>();
            }
            return itRentalIncomeResponseDto;
        }

        public List<ItRentalIncomeRequestDto> ItRentalIncomeList()
        {
            List<ItRentalIncome> itRentalIncomefromdb = _incomeTax_DL.ItRentalIncomeList();
            List<ItRentalIncomeRequestDto> itRentalIncomeRequestDto = _mapper.Map<List<ItRentalIncomeRequestDto>>(itRentalIncomefromdb);
            return itRentalIncomeRequestDto;
        }

        public async Task<ItRentalIncomeRequestDto> ItRentalIncomeById(Guid GuidItRentalIncomeId)
        {
            var itRentalIncome = await _incomeTax_DL.ItRentalIncomeById(GuidItRentalIncomeId);
            ItRentalIncomeRequestDto itRentalIncomeRequestDto = _mapper.Map<ItRentalIncomeRequestDto>(itRentalIncome);
            return itRentalIncomeRequestDto;
        }

        public async Task<ItRentalIncomeResponseDto> ItRentalIncomeUpdate(ItRentalIncomeRequestDto UserForItRentalIncome)
        {
            ItRentalIncome itRentalIncome = _mapper.Map<ItRentalIncome>(UserForItRentalIncome);

            var result = await _incomeTax_DL.ItRentalIncomeUpdate(itRentalIncome);
            ItRentalIncomeResponseDto itRentalIncomeResponseDto = new ItRentalIncomeResponseDto();
            if (result != null)
            {
                itRentalIncomeResponseDto.IsSuccessfulItRentalIncome = true;
            }
            else
            {
                itRentalIncomeResponseDto.Errors = new List<string>();
            }
            return itRentalIncomeResponseDto;
        }

        public async Task<bool> DeleteItRentalIncome(Guid GuidItRentalIncomeId)
        {
            var itRentalIncomeToDelete = await _incomeTax_DL.DeleteItRentalIncome(GuidItRentalIncomeId);
            return itRentalIncomeToDelete != null;
        }
    }
}
