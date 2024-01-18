using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Loan_DL : ILoan_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Loan_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<Loan> CreateLoan(Loan loan)
        {
            var result = await _SD_NemoDbContext.AddAsync(loan);
            _SD_NemoDbContext.SaveChanges();
            return loan;
        }

        public List<Loan> LoanList()
        {
            var result = _SD_NemoDbContext;
            return result.Loans.ToList();
        }

        public async Task<Loan> LoanById(Guid guidCompanyId)
        {

            var Loandto = await _SD_NemoDbContext.Loans.FindAsync(guidCompanyId);
           
            return Loandto;

        }
        public async Task<Loan> LoanUpdate(Loan loan)
        {
            _SD_NemoDbContext.Entry(loan).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return loan;
        }

        public async Task<bool> DeleteLoan(Guid guidLoanId)
        {
            var loanToDelet = await _SD_NemoDbContext.Loans.FirstOrDefaultAsync(x => x.Id == guidLoanId);
            var result = _SD_NemoDbContext.Loans.Remove(loanToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        ///EmployeeLoanPayment..............x............x........................x......................x.................x



        public async Task<EmployeeLoanPayment> CreateEmployeeLoanPayment(EmployeeLoanPayment employeeLoanPayment)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanPayment);
            _SD_NemoDbContext.SaveChanges();
            return employeeLoanPayment;
        }

        public List<EmployeeLoanPayment> EmployeeLoanPaymentDtoList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeLoanPayments.ToList();
        }

        public async Task<EmployeeLoanPayment> EmployeeLoanPaymentById(Guid guidEmployeeLoanPaymentId)
        {

            var employeeLoanPayment = await _SD_NemoDbContext.EmployeeLoanPayments.FindAsync(guidEmployeeLoanPaymentId);

            return employeeLoanPayment;

        }
        public async Task<EmployeeLoanPayment> EmployeeLoanPaymentUpdate(EmployeeLoanPayment  employeeLoanPayment)
        {
            _SD_NemoDbContext.Entry(employeeLoanPayment).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLoanPayment;
        }

        public async Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId)
        {
            var employeeLoanPaymentToDelet = await _SD_NemoDbContext.EmployeeLoanPayments.FirstOrDefaultAsync(x => x.Id == guidEmployeeLoanPaymentId);
            var result = _SD_NemoDbContext.EmployeeLoanPayments.Remove(employeeLoanPaymentToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        ////EmployeeLoanRecoveryDto,.........................x...............x.....................x............................x.......x



        public async Task<EmployeeLoanRecovery> CreateEmployeeLoanRecovery(EmployeeLoanRecovery employeeLoanRecovery)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanRecovery);
            _SD_NemoDbContext.SaveChanges();
            return employeeLoanRecovery;
        }

        public List<EmployeeLoanRecovery> EmployeeLoanRecoveryDtoList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeLoanRecoveries.ToList();
        }

        public async Task<EmployeeLoanRecovery> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId)
        {

            var employeeLoanPayment = await _SD_NemoDbContext.EmployeeLoanRecoveries.FindAsync(guidEmployeeLoanRecoveryId);

            return employeeLoanPayment;

        }
        public async Task<EmployeeLoanRecovery> EmployeeLoanRecoveryUpdate(EmployeeLoanRecovery employeeLoanRecovery)
        {
            _SD_NemoDbContext.Entry(employeeLoanRecovery).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLoanRecovery;
        }

        public async Task<bool> DeleteEmployeeLoanRecovery(Guid guidEmployeeLoanRecoveryId)
        {
            var employeeLoanRecoveryToDelet = await _SD_NemoDbContext.EmployeeLoanRecoveries.FirstOrDefaultAsync(x => x.Id == guidEmployeeLoanRecoveryId);
            var result = _SD_NemoDbContext.EmployeeLoanRecoveries.Remove(employeeLoanRecoveryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
