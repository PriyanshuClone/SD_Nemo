using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
//using SD.Nemo.DAL.Migrations;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class IncomeTax_DL : I_IncomeTax_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public IncomeTax_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        // House Rent

        public async Task<ItHouseRent> CreateItHouseRent(ItHouseRent itHouseRent)
        {
            var result = await _SD_NemoDbContext.AddAsync(itHouseRent);
            await _SD_NemoDbContext.SaveChangesAsync();
            return itHouseRent;
        }

        public List<ItHouseRent> ItHouseRentList()
        {
            var result = _SD_NemoDbContext;
            return result.ItHouseRents.ToList();
        }

        public async Task<ItHouseRent> ItHouseRentById(Guid GuidItHouseRentId)
        {
            var result = await _SD_NemoDbContext.ItHouseRents.FindAsync(GuidItHouseRentId);
            return result;
        }

        public async Task<ItHouseRent> ItHouseRentUpdate(ItHouseRent itHouseRent)
        {
            _SD_NemoDbContext.Entry(itHouseRent).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return itHouseRent;
        }

        public async Task<bool> DeleteItHouseRent(Guid GuidItHouseRentId)
        {
            var itHouseRent = await _SD_NemoDbContext.ItHouseRents.FirstOrDefaultAsync(x => x.GuidItHouseRentId == GuidItHouseRentId);
            var result = _SD_NemoDbContext.ItHouseRents.Remove(itHouseRent);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Home Loan Repayment

        public async Task<ItHomeLoanRepayment> CreateItHomeLoanRepayment(ItHomeLoanRepayment itHomeLoanRepayment)
        {
            var result = await _SD_NemoDbContext.AddAsync(itHomeLoanRepayment);
            await _SD_NemoDbContext.SaveChangesAsync();
            return itHomeLoanRepayment;
        }

        public List<ItHomeLoanRepayment> ItHomeLoanRepaymentList()
        {
            var result = _SD_NemoDbContext;
            return result.ItHomeLoanRepayments.ToList();
        }

        public async Task<ItHomeLoanRepayment> ItHomeLoanRepaymentById(Guid GuidItHomeLoanRepaymentId)
        {
            var result = await _SD_NemoDbContext.ItHomeLoanRepayments.FindAsync(GuidItHomeLoanRepaymentId);
            return result;
        }

        public async Task<ItHomeLoanRepayment> ItHomeLoanRepaymentUpdate(ItHomeLoanRepayment itHomeLoanRepayment)
        {
            _SD_NemoDbContext.Entry(itHomeLoanRepayment).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return itHomeLoanRepayment;
        }

        public async Task<bool> DeleteItHomeLoanRepayment(Guid GuidItHomeLoanRepaymentId)
        {
            var itHomeLoanRepayment = await _SD_NemoDbContext.ItHomeLoanRepayments.FirstOrDefaultAsync(x => x.GuidItHomeLoanRepaymentId == GuidItHomeLoanRepaymentId);
            var result = _SD_NemoDbContext.ItHomeLoanRepayments.Remove(itHomeLoanRepayment);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Rental Income

        public async Task<ItRentalIncome> CreateItRentalIncome(ItRentalIncome itRentalIncome)
        {
            var result = await _SD_NemoDbContext.AddAsync(itRentalIncome);
            await _SD_NemoDbContext.SaveChangesAsync();
            return itRentalIncome;
        }

        public List<ItRentalIncome> ItRentalIncomeList()
        {
            var result = _SD_NemoDbContext;
            return result.ItRentalIncomes.ToList();
        }

        public async Task<ItRentalIncome> ItRentalIncomeById(Guid GuidItRentalIncomeId)
        {
            var result = await _SD_NemoDbContext.ItRentalIncomes.FindAsync(GuidItRentalIncomeId);
            return result;
        }

        public async Task<ItRentalIncome> ItRentalIncomeUpdate(ItRentalIncome itRentalIncome)
        {
            _SD_NemoDbContext.Entry(itRentalIncome).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return itRentalIncome;
        }

        public async Task<bool> DeleteItRentalIncome(Guid GuidItRentalIncomeId)
        {
            var itRentalIncome = await _SD_NemoDbContext.ItRentalIncomes.FirstOrDefaultAsync(x => x.GuidItRentalIncomeId == GuidItRentalIncomeId);
            var result = _SD_NemoDbContext.ItRentalIncomes.Remove(itRentalIncome);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
