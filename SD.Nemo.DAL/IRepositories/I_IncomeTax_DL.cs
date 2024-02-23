using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface I_IncomeTax_DL
    {
        // House Rent
        Task<ItHouseRent> CreateItHouseRent(ItHouseRent itHouseRent);

        List<ItHouseRent> ItHouseRentList();

        Task<ItHouseRent> ItHouseRentById(Guid GuidItHouseRentId);

        Task<ItHouseRent> ItHouseRentUpdate(ItHouseRent itHouseRent);

        Task<bool> DeleteItHouseRent(Guid GuidItHouseRentId);

        // Home Loan Repayment

        Task<ItHomeLoanRepayment> CreateItHomeLoanRepayment(ItHomeLoanRepayment itHomeLoanRepayment);

        List<ItHomeLoanRepayment> ItHomeLoanRepaymentList();

        Task<ItHomeLoanRepayment> ItHomeLoanRepaymentById(Guid GuidItHomeLoanRepaymentId);

        Task<ItHomeLoanRepayment> ItHomeLoanRepaymentUpdate(ItHomeLoanRepayment itHomeLoanRepayment);

        Task<bool> DeleteItHomeLoanRepayment(Guid GuidItHomeLoanRepaymentId);

        // Rental Income

        Task<ItRentalIncome> CreateItRentalIncome(ItRentalIncome itRentalIncome);

        List<ItRentalIncome> ItRentalIncomeList();

        Task<ItRentalIncome> ItRentalIncomeById(Guid GuidItRentalIncomeId);

        Task<ItRentalIncome> ItRentalIncomeUpdate(ItRentalIncome itRentalIncome);

        Task<bool> DeleteItRentalIncome(Guid GuidItRentalIncomeId);
    }
}
