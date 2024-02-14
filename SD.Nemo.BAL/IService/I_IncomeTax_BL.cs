using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface I_IncomeTax_BL
    {
        // House Rent
        Task<ItHouseRentResponseDto> CreateItHouseRent(ItHouseRentRequestDto UserForItHouseRent);

        List<ItHouseRentRequestDto> ItHouseRentList();

        Task<ItHouseRentRequestDto> ItHouseRentById(Guid GuidItHouseRentId);

        Task<ItHouseRentResponseDto> ItHouseRentUpdate(ItHouseRentRequestDto UserForItHouseRent);

        Task<bool> DeleteItHouseRent(Guid GuidItHouseRentId);

        // Home Loan Repayment

        Task<ItHomeLoanRepaymentResponseDto> CreateItHomeLoanRepayment(ItHomeLoanRepaymentRequestDto UserForItHomeLoanRepayment);

        List<ItHomeLoanRepaymentRequestDto> ItHomeLoanRepaymentList();

        Task<ItHomeLoanRepaymentRequestDto> ItHomeLoanRepaymentById(Guid GuidItHomeLoanRepaymentId);

        Task<ItHomeLoanRepaymentResponseDto> ItHomeLoanRepaymentUpdate(ItHomeLoanRepaymentRequestDto UserForItHomeLoanRepayment);

        Task<bool> DeleteItHomeLoanRepayment(Guid GuidItHomeLoanRepaymentId);

        // Rental Income

        Task<ItRentalIncomeResponseDto> CreateItRentalIncome(ItRentalIncomeRequestDto UserForItRentalIncome);

        List<ItRentalIncomeRequestDto> ItRentalIncomeList();

        Task<ItRentalIncomeRequestDto> ItRentalIncomeById(Guid GuidItRentalIncomeId);

        Task<ItRentalIncomeResponseDto> ItRentalIncomeUpdate(ItRentalIncomeRequestDto UserForItRentalIncome);

        Task<bool> DeleteItRentalIncome(Guid GuidItRentalIncomeId);
    }
}
