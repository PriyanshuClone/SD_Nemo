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
        private readonly ITenantDbContextFactory _dbContextFactory;
        public IncomeTax_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        // House Rent

        public async Task<ItHouseRent> CreateItHouseRent(ItHouseRent itHouseRent)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(itHouseRent);
            await _SD_NemoDbContext.SaveChangesAsync();
            return itHouseRent;
        }

        public List<ItHouseRent> ItHouseRentList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItHouseRents.ToList();
        }

        public async Task<ItHouseRent> ItHouseRentById(Guid GuidItHouseRentId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.ItHouseRents.FindAsync(GuidItHouseRentId);
            return result;
        }

        public async Task<ItHouseRent> ItHouseRentUpdate(ItHouseRent itHouseRent)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(itHouseRent).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return itHouseRent;
        }

        public async Task<bool> DeleteItHouseRent(Guid GuidItHouseRentId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itHouseRent = await _SD_NemoDbContext.ItHouseRents.FirstOrDefaultAsync(x => x.Id == GuidItHouseRentId);
            var result = _SD_NemoDbContext.ItHouseRents.Remove(itHouseRent);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Home Loan Repayment

        public async Task<ItHomeLoanRepayment> CreateItHomeLoanRepayment(ItHomeLoanRepayment itHomeLoanRepayment)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(itHomeLoanRepayment);
            await _SD_NemoDbContext.SaveChangesAsync();
            return itHomeLoanRepayment;
        }

        public List<ItHomeLoanRepayment> ItHomeLoanRepaymentList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItHomeLoanRepayments.ToList();
        }

        public async Task<ItHomeLoanRepayment> ItHomeLoanRepaymentById(Guid GuidItHomeLoanRepaymentId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.ItHomeLoanRepayments.FindAsync(GuidItHomeLoanRepaymentId);
            return result;
        }

        public async Task<ItHomeLoanRepayment> ItHomeLoanRepaymentUpdate(ItHomeLoanRepayment itHomeLoanRepayment)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(itHomeLoanRepayment).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return itHomeLoanRepayment;
        }

        public async Task<bool> DeleteItHomeLoanRepayment(Guid GuidItHomeLoanRepaymentId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itHomeLoanRepayment = await _SD_NemoDbContext.ItHomeLoanRepayments.FirstOrDefaultAsync(x => x.Id == GuidItHomeLoanRepaymentId);
            var result = _SD_NemoDbContext.ItHomeLoanRepayments.Remove(itHomeLoanRepayment);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Rental Income

        public async Task<ItRentalIncome> CreateItRentalIncome(ItRentalIncome itRentalIncome)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(itRentalIncome);
            await _SD_NemoDbContext.SaveChangesAsync();
            return itRentalIncome;
        }

        public List<ItRentalIncome> ItRentalIncomeList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItRentalIncomes.ToList();
        }

        public async Task<ItRentalIncome> ItRentalIncomeById(Guid GuidItRentalIncomeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.ItRentalIncomes.FindAsync(GuidItRentalIncomeId);
            return result;
        }

        public async Task<ItRentalIncome> ItRentalIncomeUpdate(ItRentalIncome itRentalIncome)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(itRentalIncome).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return itRentalIncome;
        }

        public async Task<bool> DeleteItRentalIncome(Guid GuidItRentalIncomeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itRentalIncome = await _SD_NemoDbContext.ItRentalIncomes.FirstOrDefaultAsync(x => x.Id == GuidItRentalIncomeId);
            var result = _SD_NemoDbContext.ItRentalIncomes.Remove(itRentalIncome);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
