using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;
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
        //private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly SD_NemoDbContext _SD_NemoDbContext;

        //public Loan_DL(ITenantDbContextFactory dbContextFactory)
        //{
        //    _dbContextFactory = dbContextFactory;
        //}

        public Loan_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }


      //  private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<EmployeeLoanPayment> CreateLoanComman(EmployeeLoanPayment loanPayment)
        {
           // using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(loanPayment);
            _SD_NemoDbContext.SaveChanges();
            return loanPayment;
        }

        public async Task<EmployeeLoanDue> CreateLoanComman(EmployeeLoanDue employeeLoanDue)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanDue);
            _SD_NemoDbContext.SaveChanges();
            return employeeLoanDue;
        }

        //public async Task<EmployeeLoanPayment> LoanUpdateComman(EmployeeLoanPayment employeeLoanPayment)
        //{
        //   // using var _SD_NemoDbContext = GetDbContext();
        //    _SD_NemoDbContext.Entry(employeeLoanPayment).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return employeeLoanPayment;
        //}

        //public async Task<EmployeeLoanDue> LoanUpdateComman(EmployeeLoanDue employeeLoanDue)
        //{
        //   // using var _SD_NemoDbContext = GetDbContext();
        //    _SD_NemoDbContext.Entry(employeeLoanDue).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return employeeLoanDue;
        //}

        // Data Layer
        public async Task<EmployeeLoanPayment> LoanUpdateComman(EmployeeLoanPayment employeeLoanPayment)
        {
            var dbContext = _SD_NemoDbContext;

            var existingEntry = dbContext.ChangeTracker.Entries<EmployeeLoanPayment>()
                .FirstOrDefault(e => e.Entity.EmployeeLoanPaymentId == employeeLoanPayment.EmployeeLoanPaymentId);

            if (existingEntry != null)
            {
                // Already tracked, update properties if needed, or just set strictly to modified if we want to force full update
                // Since we passed in the object that is likely the tracked one (or a reference to it), 
                // we can just ensure it's marked as modified.
                if (existingEntry.Entity != employeeLoanPayment)
                {
                    // If passing a different instance for same ID, copy values (simple mapping) or just error. 
                    // In our BL logic, we seem to be passing the tracked instance.
                    dbContext.Entry(existingEntry.Entity).CurrentValues.SetValues(employeeLoanPayment);
                }
            }
            else
            {
                dbContext.Attach(employeeLoanPayment);
                dbContext.Entry(employeeLoanPayment).State = EntityState.Modified;
            }

            await dbContext.SaveChangesAsync();
            return employeeLoanPayment;
        }

        public async Task<EmployeeLoanDue> LoanUpdateComman(EmployeeLoanDue employeeLoanDue)
        {
            var dbContext = _SD_NemoDbContext;

            var existingEntry = dbContext.ChangeTracker.Entries<EmployeeLoanDue>()
                .FirstOrDefault(e => e.Entity.EmployeeLoanDueId == employeeLoanDue.EmployeeLoanDueId);

            if (existingEntry != null)
            {
                if (existingEntry.Entity != employeeLoanDue)
                {
                    dbContext.Entry(existingEntry.Entity).CurrentValues.SetValues(employeeLoanDue);
                }
                // Ensure EF knows it's modified (if we just changed props on tracked entity, this is auto, but to be safe)
                // However, doing State = Modified on tracked entity forces all cols update.
                dbContext.Entry(existingEntry.Entity).State = EntityState.Modified; 
            }
            else
            {
                dbContext.Attach(employeeLoanDue);
                dbContext.Entry(employeeLoanDue).State = EntityState.Modified;
            }

            await dbContext.SaveChangesAsync();
            return employeeLoanDue;
        }


        public async Task DeleteDuesByRemarksAsync(Guid paymentId, Guid keepDueId)
        {

            var dues = await _SD_NemoDbContext.EmployeeLoanDues
       .Where(d =>
           d.EmployeeLoanPayementId == paymentId &&
           d.EmployeeLoanDueId != keepDueId &&
           d.Remarks == "Unpaid"
       )
       .ToListAsync(); // ✅ Correct placement of parentheses

            if (dues.Any())
            {
                _SD_NemoDbContext.EmployeeLoanDues.RemoveRange(dues);
                await _SD_NemoDbContext.SaveChangesAsync();
            }
        }


        public async Task<EmployeeLoanDue> LoanDeleteComman(Guid EmployeeLoanDueId)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var employeeLoanDue = await _SD_NemoDbContext.EmployeeLoanDues.FindAsync(EmployeeLoanDueId);

            if (employeeLoanDue == null)
            {
                throw new Exception("Record not found");
            }

            _SD_NemoDbContext.EmployeeLoanDues.Remove(employeeLoanDue);
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeLoanDue;

        }

        public async Task DeleteEmployeeLoanDuesAsync(List<Guid> ids)
        {
            if (ids == null || !ids.Any()) return;

            // Use raw SQL to bypass EF tracking completely
            // Build parameterized query to avoid SQL injection
            var parameters = new List<Microsoft.Data.SqlClient.SqlParameter>();
            var paramNames = new List<string>();
            
            for (int i = 0; i < ids.Count; i++)
            {
                var paramName = $"@p{i}";
                paramNames.Add(paramName);
                parameters.Add(new Microsoft.Data.SqlClient.SqlParameter(paramName, ids[i]));
            }
            
            var sql = $"DELETE FROM EmployeeLoanDues WHERE EmployeeLoanDueId IN ({string.Join(",", paramNames)})";
            
            // Log the SQL and first few IDs for debugging
            Log.Information($"Executing SQL: {sql}");
            Log.Information($"Deleting IDs: {string.Join(", ", ids.Take(3))}... (total: {ids.Count})");
            
            var rowsAffected = await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql, parameters.ToArray());
            
            Log.Information($"Rows affected by DELETE: {rowsAffected}");
            
            // Force save to ensure deletion is committed
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task<int> ExecuteRawSql(string sql, params Microsoft.Data.SqlClient.SqlParameter[] parameters)
        {
            var rowsAffected = await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql, parameters);
            return rowsAffected;
        }

        public async Task<int> ExecuteScalarSql(string sql, params Microsoft.Data.SqlClient.SqlParameter[] parameters)
        {
            using var command = _SD_NemoDbContext.Database.GetDbConnection().CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddRange(parameters);
            
            await _SD_NemoDbContext.Database.OpenConnectionAsync();
            var result = await command.ExecuteScalarAsync();
            await _SD_NemoDbContext.Database.CloseConnectionAsync();
            
            return Convert.ToInt32(result);
        }

        //Loan.........................................................x..............................................................x............................................................x

        public async Task<Loan> CreateLoan(Loan loan)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(loan);
            _SD_NemoDbContext.SaveChanges();
            return loan;
        }

        public List<Loan> LoanList()
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.Loans.Include(P => P.PayHead).ToList();

        }

        public List<Loan> LoanListByBranchId(Guid branchId)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            return _SD_NemoDbContext.Loans
                .Include(P => P.PayHead)
                    .ThenInclude(ph => ph.PayHeadGroup)
                        .ThenInclude(pg => pg.PayHeadGroupMappings)
                .Where(l => l.Status == 1 && 
                           l.PayHead != null &&
                           l.PayHead.PayHeadGroup != null &&
                           l.PayHead.PayHeadGroup.PayHeadGroupMappings != null &&
                           l.PayHead.PayHeadGroup.PayHeadGroupMappings
                               .Any(m => m.CompanyBranchId == branchId && m.Status == 1))
                .ToList();
        }

        public async Task<Loan> LoanById(Guid LoanId)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var Loandto = await _SD_NemoDbContext.Loans
                .Include(C => C.PayHead)
                    .ThenInclude(P => P.PayHeadGroup)
                .FirstOrDefaultAsync(x => x.LoanId == LoanId);

            return Loandto;

        }
        public async Task<Loan> LoanUpdate(Loan loan)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(loan).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return loan;
        }

        public async Task<bool> DeleteLoan(Guid guidLoanId)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var loanToDelet = await _SD_NemoDbContext.Loans.FirstOrDefaultAsync(x => x.LoanId == guidLoanId);
            var result = _SD_NemoDbContext.Loans.Remove(loanToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        ///EmployeeLoanPayment..............x............x........................x......................x.................x

        public async Task<EmployeeLoanPayment> CreateEmployeeLoanPayment(EmployeeLoanPayment employeeLoanPayment)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanPayment);
            _SD_NemoDbContext.SaveChanges();
            return employeeLoanPayment;
        }

        public async Task<EmployeeLoanPayment> EmployeeLoanPaymentUpdate(EmployeeLoanPayment  employeeLoanPayment)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeLoanPayment).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLoanPayment;
        }

        public async Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId)
        {
           // using var _SD_NemoDbContext = GetDbContext();
            var employeeLoanPaymentToDelet = await _SD_NemoDbContext.EmployeeLoanPayments.FirstOrDefaultAsync(x => x.EmployeeLoanPaymentId == guidEmployeeLoanPaymentId);
            var result = _SD_NemoDbContext.EmployeeLoanPayments.Remove(employeeLoanPaymentToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //EmployeeLoanDue..................x...........................x............................x................................x.............................x

        public List<EmployeeLoanPayment> EmployeeLoanPaymnetList()
        {
           // using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeLoanPayments
                  .Include(Eb => Eb.EmployeeBasicDetail)
                  .Include(E => E.EmployeeLoanDues)
                 .Include(L => L.Loan)
                 .ThenInclude(P => P.PayHead)

                .ToList();
        }

        public async Task<List<EmployeeLoanPayment>> EmployeeLoanPaymentListByEmployeeID(Guid EmployeeID)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            return await _SD_NemoDbContext.EmployeeLoanPayments
                  .AsNoTracking()
                  .AsSplitQuery()
                  .Where(x => x.EmployeeId == EmployeeID)
                  .Include(Eb => Eb.EmployeeBasicDetail)
                  .Include(E => E.EmployeeLoanDues)
                      .ThenInclude(D => D.EmployeeLoanRecoveries)
                  .Include(L => L.Loan)
                      .ThenInclude(P => P.PayHead)
                  .ToListAsync();
        }



        public async Task<EmployeeLoanPayment> EmployeeLoanPaymentByID(Guid guidEmployeeLoanPaymnetId)
        {
            //using var _SD_NemoDbContext = GetDbContext();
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
            //using var _SD_NemoDbContext = GetDbContext();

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
           // using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanRecovery);
            _SD_NemoDbContext.SaveChanges();
            return employeeLoanRecovery;
        }

        public List<EmployeeLoanRecovery> EmployeeLoanRecoveryDtoList()
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeLoanRecoveries
                 .Include(C => C.EmployeeLoanDue).ThenInclude(T => T.EmployeeLoanPayment)
                 .ThenInclude(E => E.EmployeeBasicDetail)
                 .Include(E => E.EmployeeLoanDue).ThenInclude(T => T.EmployeeLoanPayment).ThenInclude(E => E.Loan)
                .ToList();
        }

        public async Task<EmployeeLoanRecovery> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId)
        {
            //using var _SD_NemoDbContext = GetDbContext();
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
           // using var _SD_NemoDbContext = GetDbContext();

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
           // using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeLoanRecovery).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLoanRecovery;
        }

        public async Task<bool> DeleteEmployeeLoanRecovery(Guid guidEmployeeLoanRecoveryId)
        {
           // using var _SD_NemoDbContext = GetDbContext();
            var employeeLoanRecoveryToDelet = await _SD_NemoDbContext.EmployeeLoanRecoveries.FirstOrDefaultAsync(x => x.EmployeeLoanRecoveryId == guidEmployeeLoanRecoveryId);
            var result = _SD_NemoDbContext.EmployeeLoanRecoveries.Remove(employeeLoanRecoveryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //Loanrequest///
        public async Task<EmployeeLoanRequest> CreateEmployeeLoanrequest(EmployeeLoanRequest employeeLoanRequest)
        {
           // using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanRequest);
            _SD_NemoDbContext.SaveChanges();
            return employeeLoanRequest;
        }

        public List<EmployeeLoanRequest> EmployeeLoanrequestList()
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.employeeLoanRequests
                  .Include(Eb => Eb.EmployeeBasicDetail)
                 .Include(L => L.Loan)
                 .ThenInclude(P => P.PayHead)
                .ToList();
        }


        public List<EmployeeLoanRequest> EmployeeLoanrequestListByEmployeeID(Guid EmployeeID)
        {
           // using var _SD_NemoDbContext = GetDbContext();
            return _SD_NemoDbContext.employeeLoanRequests
                                     .Include (Eb => Eb.EmployeeBasicDetail)
                                       .Include(L => L.Loan)
                                          .ThenInclude(P => P.PayHead)
                                    .Where(x => x.EmployeeId == EmployeeID)
                                    .ToList();
        }





        public async Task<bool> UpdateColumnLoanRequest(Guid id, string? newValue)
        {
           // using var _SD_NemoDbContext = GetDbContext(); 

            var entity = await _SD_NemoDbContext.employeeLoanRequests.FirstOrDefaultAsync(e => e.EmployeeLoanRequestId == id);
            if (entity == null)
            {
                return false;
            }

            entity.RequestStatus = newValue;
            _SD_NemoDbContext.Entry(entity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return true;
        }


        public async Task<List<EmployeeLoanRequest>> GetLoanRequestsByManagerIdAsync(Guid managerId)
        {
            //using var _SD_NemoDbContext = GetDbContext();
            var laonRequests = await _SD_NemoDbContext.employeeLoanRequests  
                 .Include(r => r.Loan)
                .Include(r => r.EmployeeBasicDetail) 
                .Where(r => r.EmployeeBasicDetail.ManagerId == managerId && r.RequestStatus == "Pending" )
                .ToListAsync();
            return laonRequests;
        }


        public async Task<EmployeeLoanRequest> GetLoanRequestByIdAsync(Guid requestId)
        {
           // using var _SD_NemoDbContext = GetDbContext();
            var loanRequest = await _SD_NemoDbContext.employeeLoanRequests
                 .Include (r =>r.Loan)
                .Include(r => r.EmployeeBasicDetail)
                .FirstOrDefaultAsync(r => r.EmployeeLoanRequestId == requestId);

            return loanRequest;
        }


        public async Task<List<EmployeeLoanRequest>> GetAllLoanAction()
        {
           // using var _SD_NemoDbContext = GetDbContext();
            var data = await _SD_NemoDbContext.employeeLoanRequests
                  .Include(r => r.Loan)
                .Include(x => x.EmployeeBasicDetail)               
                 .Where(x => x.RequestStatus == "Approved")
                .ToListAsync();
            return data;
        }



    }
}
