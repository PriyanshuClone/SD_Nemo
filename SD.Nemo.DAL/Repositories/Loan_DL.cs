using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using Serilog;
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

        public async Task<EmployeeLoanPayment> CreateLoanComman(EmployeeLoanPayment loanPayment)
        {
            var result = await _SD_NemoDbContext.AddAsync(loanPayment);
            _SD_NemoDbContext.SaveChanges();
            return loanPayment;
        }

        public async Task<EmployeeLoanDue> CreateLoanComman(EmployeeLoanDue employeeLoanDue)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanDue);
            _SD_NemoDbContext.SaveChanges();
            return employeeLoanDue;
        }

        public async Task<EmployeeLoanPayment> LoanUpdateComman(EmployeeLoanPayment employeeLoanPayment)
        {
            _SD_NemoDbContext.Entry(employeeLoanPayment).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLoanPayment;
        }

        public async Task<EmployeeLoanDue> LoanUpdateComman(EmployeeLoanDue employeeLoanDue)
        {
            _SD_NemoDbContext.Entry(employeeLoanDue).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLoanDue;
        }


        public async Task<EmployeeLoanDue> LoanDeleteComman(Guid EmployeeLoanDueId)
        {
            var employeeLoanDue = await _SD_NemoDbContext.EmployeeLoanDues.FindAsync(EmployeeLoanDueId);

            if (employeeLoanDue == null)
            {
                throw new Exception("Record not found");
            }

            _SD_NemoDbContext.EmployeeLoanDues.Remove(employeeLoanDue);
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeLoanDue;

        }




        //Loan.........................................................x..............................................................x............................................................x

        public async Task<Loan> CreateLoan(Loan loan)
        {
            var result = await _SD_NemoDbContext.AddAsync(loan);
            _SD_NemoDbContext.SaveChanges();
            return loan;
        }

        public List<Loan> LoanList()
        {
            var result = _SD_NemoDbContext;
            return result.Loans.Include(P => P.PayHead).ToList();
        }

        public async Task<Loan> LoanById(Guid LoanId)
        {

            var Loandto = await _SD_NemoDbContext.Loans.Include(C => C.PayHead).FirstOrDefaultAsync(x => x.LoanId == LoanId);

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
            var loanToDelet = await _SD_NemoDbContext.Loans.FirstOrDefaultAsync(x => x.LoanId == guidLoanId);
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

       

        public async Task<EmployeeLoanPayment> EmployeeLoanPaymentUpdate(EmployeeLoanPayment  employeeLoanPayment)
        {
            _SD_NemoDbContext.Entry(employeeLoanPayment).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLoanPayment;
        }

        public async Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId)
        {
            var employeeLoanPaymentToDelet = await _SD_NemoDbContext.EmployeeLoanPayments.FirstOrDefaultAsync(x => x.EmployeeLoanPaymentId == guidEmployeeLoanPaymentId);
            var result = _SD_NemoDbContext.EmployeeLoanPayments.Remove(employeeLoanPaymentToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //EmployeeLoanDue..................x...........................x............................x................................x.............................x

        public List<EmployeeLoanPayment> EmployeeLoanPaymnetList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeLoanPayments
                  .Include(Eb => Eb.EmployeeBasicDetail)
                  .Include(E => E.EmployeeLoanDues)
                 .Include(L => L.Loan)
                 .ThenInclude(P => P.PayHead)

                .ToList();
        }


        public List<EmployeeLoanPayment> EmployeeLoanPaymentListByEmployeeID(Guid EmployeeID)
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeLoanPayments
                  .Include(Eb => Eb.EmployeeBasicDetail)
                  .Include(E => E.EmployeeLoanDues)
                 .ThenInclude(D => D.EmployeeLoanRecoveries)
                 .Include(L => L.Loan)
                 .ThenInclude(P => P.PayHead)
                  .Where(x => x.EmployeeId == EmployeeID).ToList();
        }



        public async Task<EmployeeLoanPayment> EmployeeLoanPaymentByID(Guid guidEmployeeLoanPaymnetId)
        {

            var employeeLoanDue = await _SD_NemoDbContext.EmployeeLoanPayments
                 .Include(Eb => Eb.EmployeeBasicDetail)
                 .Include(L => L.Loan)
                 .Include(E => E.EmployeeLoanDues.OrderBy(d => d.DueDate)) // Ordering Loan Dues by DueDate
                 .ThenInclude(L => L.EmployeeLoanRecoveries)

                .FirstOrDefaultAsync(x => x.EmployeeLoanPaymentId == guidEmployeeLoanPaymnetId);

            return employeeLoanDue;

        }




        public async Task<EmployeeLoanPayment> EmployeeLoandueByID(Guid EmployeeLoanDueId)

        {

            var employeeLoanDue = await _SD_NemoDbContext.EmployeeLoanPayments

                .AsNoTracking()
                .Where(x => x.EmployeeLoanDues.Any(d => d.EmployeeLoanDueId == EmployeeLoanDueId))

                .Select(x => new EmployeeLoanPayment

                {

                    EmployeeLoanPaymentId = x.EmployeeLoanPaymentId,

                    EmployeeId = x.EmployeeId,

                    Balance = x.Balance,

                    EmployeeBasicDetail = x.EmployeeBasicDetail,

                    Loan = x.Loan,

                    EmployeeLoanDues = x.EmployeeLoanDues

                        .Where(d => d.EmployeeLoanDueId == EmployeeLoanDueId)

                        .Select(d => new EmployeeLoanDue

                        {

                            EmployeeLoanDueId = d.EmployeeLoanDueId,

                            EmployeeLoanPayementId = d.EmployeeLoanPayementId,

                            InstallmentAmountDue = d.InstallmentAmountDue,

                            InterestAmountDue = d.InterestAmountDue,

                            DueDate = d.DueDate,

                            Remarks = d.Remarks

                        })

                        .ToList()

                })

                .FirstOrDefaultAsync();


            return employeeLoanDue;

        }






        //EmployeeLoanRecoveryDto,.........................x...............x.....................x............................x.......x



        public async Task<EmployeeLoanRecovery> CreateEmployeeLoanRecovery(EmployeeLoanRecovery employeeLoanRecovery)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanRecovery);
            _SD_NemoDbContext.SaveChanges();
            return employeeLoanRecovery;
        }

        public List<EmployeeLoanRecovery> EmployeeLoanRecoveryDtoList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeLoanRecoveries
                 .Include(C => C.EmployeeLoanDue).ThenInclude(T => T.EmployeeLoanPayment)
                 .ThenInclude(E => E.EmployeeBasicDetail)
                 .Include(E => E.EmployeeLoanDue).ThenInclude(T => T.EmployeeLoanPayment).ThenInclude(E => E.Loan)
                .ToList();
        }

        public async Task<EmployeeLoanRecovery> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId)
        {

            var employeeLoanPayment = await _SD_NemoDbContext.EmployeeLoanRecoveries
                .Include(C => C.EmployeeLoanDue).ThenInclude(T => T.EmployeeLoanPayment)
                 .ThenInclude(E => E.EmployeeBasicDetail)
                 .Include(E => E.EmployeeLoanDue).ThenInclude(T => T.EmployeeLoanPayment).ThenInclude(E => E.Loan)
                // .Include(C => C.EmployeeLoanPayment).ThenInclude(E => E.EmployeeBasicDetail)
                .FirstOrDefaultAsync(x => x.EmployeeLoanRecoveryId == guidEmployeeLoanRecoveryId);

            return employeeLoanPayment;

        }


        public async Task<EmployeeLoanRecovery> EmployeeLoanRecoverydueById(Guid guiddueid)
        {

            var employeeLoanPayment = await _SD_NemoDbContext.EmployeeLoanRecoveries
                .Include(C => C.EmployeeLoanDue).ThenInclude(T => T.EmployeeLoanPayment)
                 .ThenInclude(E => E.EmployeeBasicDetail)
                 .Include(E => E.EmployeeLoanDue).ThenInclude(T => T.EmployeeLoanPayment).ThenInclude(E => E.Loan)
                // .Include(C => C.EmployeeLoanPayment).ThenInclude(E => E.EmployeeBasicDetail)
                .FirstOrDefaultAsync(x => x.EmployeeLoanDueId == guiddueid);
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
            var employeeLoanRecoveryToDelet = await _SD_NemoDbContext.EmployeeLoanRecoveries.FirstOrDefaultAsync(x => x.EmployeeLoanRecoveryId == guidEmployeeLoanRecoveryId);
            var result = _SD_NemoDbContext.EmployeeLoanRecoveries.Remove(employeeLoanRecoveryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
