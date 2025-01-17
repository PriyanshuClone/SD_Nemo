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
    public class Salary_DL : ISalary_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Salary_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public async Task<List<EmployeeBasicDetail>> SalaryEmployeeDetailList(Guid guidEmployeeId, string EmployeeCode, string AttendanceMonth, string Year)
        {
            return await _SD_NemoDbContext.EmployeeBasicDetails
                .Where(x => x.EmployeeId == guidEmployeeId || x.EmployeeCode == EmployeeCode)
                .Include(ctc => ctc.EmployeeCtcs)
                    .ThenInclude(ctcD => ctcD.EmployeeCtcDetails)
                    .ThenInclude(p => p.PayHead)
                    .ThenInclude(g => g.PayHeadGroup)
                .Include(bd => bd.EmployeeBankDetails)
                .Include(at => at.EmployeeAttendances.Where(x => x.AttendanceMonth == AttendanceMonth && x.AttendanceYear == Year))
                .Include(lp => lp.EmployeeLoanPayments)
                    .ThenInclude(lpl => lpl.Loan)
                    .ThenInclude(p => p.PayHead)
                    .ThenInclude(g => g.PayHeadGroup)
                .Include(lp => lp.EmployeeLoanPayments)
                    .ThenInclude(lpD => lpD.EmployeeLoanDues).AsNoTracking()
                .ToListAsync();
        }

       
        //Salary APi ...............................x..............................................x..............................x...........................................x



        public async Task<Salary> CreateSalary(Salary salary)
        {
            var result = await _SD_NemoDbContext.AddAsync(salary);
            _SD_NemoDbContext.SaveChanges();
            return salary;
        }


        public async Task<List<SalaryDetail>> CreateSalary(List<SalaryDetail> salaryDetails)
        {
            foreach (var Data in salaryDetails)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return salaryDetails;
        }


        public async Task<List<SalaryLoanRecovery>> CreateSalary(List<SalaryLoanRecovery> salaryLoanRecoveries)
        {
            foreach (var Data in salaryLoanRecoveries)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return salaryLoanRecoveries;
        }



        //public List<Salary> SalaryList()
        //{
        //    return _SD_NemoDbContext.Salaries
        //         .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Designation)
        //          .Include(B => B.EmployeeBankDetail)
        //         .Include(A => A.EmployeeAttendance)
        //        .Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency)
        //        .Include(Sd => Sd.SalaryDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
        //        .Include(Sd => Sd.SalaryDetails).ThenInclude(Ec => Ec.EmployeeCtcDetail)
        //        .Include(Sl => Sl.SalaryLoanRecoveries).ThenInclude(El => El.EmployeeLoanRecovery)

        //        .ToList();
        //}

        public async Task<Salary> SalaryByMonth(string Month)
        {

            var Salarydto = await _SD_NemoDbContext.Salaries
                    .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                  .Include(B => B.EmployeeBankDetail)
                 .Include(A => A.EmployeeAttendance)
                .Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency)
                .Include(Sd => Sd.SalaryDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
                .Include(Sd => Sd.SalaryDetails).ThenInclude(Ec => Ec.EmployeeCtcDetail)
                .Include(Sl => Sl.SalaryLoanRecoveries).ThenInclude(El => El.EmployeeLoanRecovery)

                .FirstOrDefaultAsync(x => x.Month == Month);

            return Salarydto;

        }


        public async Task<List<Salary>> SalaryList()
        {
            return await _SD_NemoDbContext.Salaries
                  .AsNoTracking() // Apply AsNoTracking here
                .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                .Include(B => B.EmployeeBankDetail)
                .Include(A => A.EmployeeAttendance)
                .Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency)
                .Include(Sd => Sd.SalaryDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
                .Include(Sd => Sd.SalaryDetails).ThenInclude(Ec => Ec.EmployeeCtcDetail)
                .Include(Sl => Sl.SalaryLoanRecoveries).ThenInclude(El => El.EmployeeLoanRecovery)
                .ThenInclude(D => D.EmployeeLoanDue).ThenInclude(P => P.EmployeeLoanPayment).ThenInclude(L => L.Loan)

                .ToListAsync();
        }



        public async Task<Salary> SalaryById(Guid guidSalaryId)
        {

            var Salarydto = await _SD_NemoDbContext.Salaries
                       .AsNoTracking() // Apply AsNoTracking here
                    .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                  .Include(B => B.EmployeeBankDetail)
                 .Include(A => A.EmployeeAttendance)
                .Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency)
                .Include(Sd => Sd.SalaryDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
                .Include(Sd => Sd.SalaryDetails).ThenInclude(Ec => Ec.EmployeeCtcDetail)
                .Include(Sl => Sl.SalaryLoanRecoveries).ThenInclude(El => El.EmployeeLoanRecovery)
                .ThenInclude(D => D.EmployeeLoanDue).ThenInclude(P => P.EmployeeLoanPayment).ThenInclude(L => L.Loan).ThenInclude(P => P.PayHead)


                .FirstOrDefaultAsync(x => x.SalaryID == guidSalaryId);

            return Salarydto;

        }


        public async Task<Salary> SalaryByEmployeeIdandMonth(Guid? guidEmployeeId, string? month , string Year)
        {
            Log.Information("Entering SalaryByEmployeeIdandMonth  in DAl from the database.");
            var Salarydto = await _SD_NemoDbContext.Salaries
                 .AsNoTracking() // Apply AsNoTracking here
                 .Include(B => B.EmployeeBankDetail)
                 .Include(A => A.EmployeeAttendance)
                .Include(Sd => Sd.SalaryDetails)
                .Include(Sl => Sl.SalaryLoanRecoveries)
                .FirstOrDefaultAsync(T => T.EmployeeId == guidEmployeeId && T.Month == month && T.SalaryYear == Year);
            Log.Information("Successfully retrieved salary data for EmployeeId: {EmployeeId} and Month: {Month}.", guidEmployeeId, month);
            Log.Information("Exiting SalaryByEmployeeIdandMonth in DAL");
            return Salarydto;
        }


        public async Task<Salary> SalaryUpdate(Salary salary)
        {
            _SD_NemoDbContext.Entry(salary).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return salary;
        }

        public async Task<EmployeeAttendance> SalaryEmployeeAttendanceUpdate(EmployeeAttendance employeeAttendance)
        {
            var existingEmployeeAttendance = _SD_NemoDbContext.EmployeeAttendances.Local
           .FirstOrDefault(ea => ea.EmployeeAttendanceId == employeeAttendance.EmployeeAttendanceId);

            if (existingEmployeeAttendance != null)
            {
                _SD_NemoDbContext.Entry(existingEmployeeAttendance).State = EntityState.Detached;
            }
            //
            _SD_NemoDbContext.Entry(employeeAttendance).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeAttendance;
        }

        public async Task<List<SalaryDetail>> SalaryUpdate(List<SalaryDetail> salaryDetails)
        {
            foreach (var Data in salaryDetails)
            {
                _SD_NemoDbContext.Entry(Data).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
            }

            return salaryDetails;
        }


        public async Task<List<SalaryLoanRecovery>> SalaryUpdate(List<SalaryLoanRecovery> salaryLoanRecoveries)
        {
            foreach (var Data in salaryLoanRecoveries)
            {
                _SD_NemoDbContext.Entry(Data).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
            }

            return salaryLoanRecoveries;
        }



        public async Task<bool> DeleteSalary(Guid guidSalaryId)
        {

            Log.Information("Enter DeleteSalary with SalaryID: {SalaryID}", guidSalaryId);
            var SalaryToDelet = await _SD_NemoDbContext.Salaries.FirstOrDefaultAsync(x => x.SalaryID == guidSalaryId);
            var result = _SD_NemoDbContext.Salaries.Remove(SalaryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            Log.Information("Successfully deleted Salary for SalaryID: {SalaryID}", guidSalaryId);
            return true;
        }


        public async Task<bool> DeleteEmployeeLoanRecoverySalary(Guid EmployeeLoanRecoveryId)
        {
            Log.Information("Enter DeleteEmployeeLoanRecoverySalary with EmployeeLoanRecoveryId: {EmployeeLoanRecoveryId}", EmployeeLoanRecoveryId);
            var EmployeeLoanRecoveryToDelet = await _SD_NemoDbContext.EmployeeLoanRecoveries.FirstOrDefaultAsync(x => x.EmployeeLoanRecoveryId == EmployeeLoanRecoveryId);
            var result = _SD_NemoDbContext.EmployeeLoanRecoveries.Remove(EmployeeLoanRecoveryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            Log.Information("Successfully deleted EmployeeLoanRecovery for EmployeeLoanRecoveryId: {EmployeeLoanRecoveryId}", EmployeeLoanRecoveryId);
            Log.Information("Exit DeleteEmployeeLoanRecoverySalary with EmployeeLoanRecoveryId: {EmployeeLoanRecoveryId}", EmployeeLoanRecoveryId);
            return true;
        }


        //SalaryPaySlip............................x..........................................x...............................................x......................................x

        //public List<Salary> SalaryPaySlipList()
        //{
        //    return _SD_NemoDbContext.Salaries

        //         .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Designation)
        //            .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.EmployeeFamilyDetails)
        //          .Include(B => B.EmployeeBankDetail)
        //         .Include(A => A.EmployeeAttendance)
        //        .Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency)
        //        .Include(Sd => Sd.SalaryDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
        //        .Include(Sd => Sd.SalaryDetails).ThenInclude(Ec => Ec.EmployeeCtcDetail)
        //        .Include(Sl => Sl.SalaryLoanRecoveries).ThenInclude(El => El.EmployeeLoanRecovery)
        //        .ThenInclude(D => D.EmployeeLoanDue).ThenInclude(P => P.EmployeeLoanPayment).ThenInclude(L => L.Loan)

        //        .ToList();
        //}

        public List<Salary> SalaryPaySlipList()
        {
            return _SD_NemoDbContext.Salaries
                 .AsNoTracking() // Apply AsNoTracking here
                 .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                 .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Department)
                  .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.EmployeeIdentificationProofs)
                 .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.EmployeeStatutoryIdentityNo)
                 .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.EmployeeFamilyDetails)
                 .Include(B => B.EmployeeBankDetail)
                 .Include(A => A.EmployeeAttendance)
                 .Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency)
                 .Include(Sd => Sd.SalaryDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
                 .Include(Sd => Sd.SalaryDetails).ThenInclude(Ec => Ec.EmployeeCtcDetail)
                 .Include(Sl => Sl.SalaryLoanRecoveries).ThenInclude(El => El.EmployeeLoanRecovery)
                 .ThenInclude(D => D.EmployeeLoanDue).ThenInclude(P => P.EmployeeLoanPayment).ThenInclude(L => L.Loan).ThenInclude(P => P.PayHead)
                 .ToList();
        }


        //SalaryBulk API .........................x.................................x..................................x.......................................x


        //public async Task<List<EmployeeBasicDetail>> SalaryBulkList(Guid BranchID, Guid DepartmetId, Guid DesignationID, string AttendanceMonth)
        //{
        //    return await _SD_NemoDbContext.EmployeeBasicDetails
        //        .Where(x => x.CompanyBranchId == BranchID || x.DepartmentId == DepartmetId || x.DesignationId == DesignationID)
        //        .Include(ctc => ctc.EmployeeCtcs)
        //            .ThenInclude(ctcD => ctcD.EmployeeCtcDetails)
        //            .ThenInclude(p => p.PayHead)
        //            .ThenInclude(g => g.PayHeadGroup)
        //        .Include(bd => bd.EmployeeBankDetails)
        //        .Include(at => at.EmployeeAttendances.Where(x => x.AttendanceMonth == AttendanceMonth))
        //        .Include(lp => lp.EmployeeLoanPayments)
        //            .ThenInclude(lpl => lpl.Loan)
        //            .ThenInclude(p => p.PayHead)
        //            .ThenInclude(g => g.PayHeadGroup)
        //        .Include(lp => lp.EmployeeLoanPayments)
        //            .ThenInclude(lpD => lpD.EmployeeLoanDues).AsNoTracking()
        //        .ToListAsync();
        //}



        //public async Task<List<EmployeeBasicDetail>> SalaryBulkList(Guid? BranchID, Guid? DepartmetId, Guid? DesignationID, string AttendanceMonth)
        //{
        //    // Start with the base query
        //    var query = _SD_NemoDbContext.EmployeeBasicDetails.AsQueryable();

        //    // Apply filters based on the presence of the parameters
        //    if (BranchID.HasValue)
        //    {
        //        query = query.Where(x => x.CompanyBranchId == BranchID.Value);
        //    }

        //    if (DepartmetId.HasValue)
        //    {
        //        query = query.Where(x => x.DepartmentId == DepartmetId.Value);
        //    }

        //    if (DesignationID.HasValue)
        //    {
        //        query = query.Where(x => x.DesignationId == DesignationID.Value);
        //    }

        //    if (!string.IsNullOrEmpty(AttendanceMonth))
        //    {
        //        query = query.Include(at => at.EmployeeAttendances.Where(x => x.AttendanceMonth == AttendanceMonth));
        //    }


        //    // Apply the necessary includes
        //    query = query
        //        .Include(ctc => ctc.EmployeeCtcs)
        //            .ThenInclude(ctcD => ctcD.EmployeeCtcDetails)
        //            .ThenInclude(p => p.PayHead)
        //            .ThenInclude(g => g.PayHeadGroup)
        //        .Include(bd => bd.EmployeeBankDetails)
        //        .Include(lp => lp.EmployeeLoanPayments)
        //            .ThenInclude(lpl => lpl.Loan)
        //            .ThenInclude(p => p.PayHead)
        //            .ThenInclude(g => g.PayHeadGroup)
        //        .Include(lp => lp.EmployeeLoanPayments)
        //            .ThenInclude(lpD => lpD.EmployeeLoanDues)
        //           .ThenInclude(lpD => lpD.EmployeeLoanRecoveries)

        //        .AsNoTracking();

        //    // Return the result as a list
        //    return await query.ToListAsync();
        //}


        public async Task<List<EmployeeBasicDetail>> SalaryBulkList(
          Guid? BranchID,
          Guid? DepartmetId,
          Guid? DesignationID,
          string AttendanceMonth,
          string AttendanceYear)
        {
            var query = _SD_NemoDbContext.EmployeeBasicDetails.AsQueryable();

            if (BranchID.HasValue)
            {
                query = query.Where(x => x.CompanyBranchId == BranchID.Value);
            }

            if (DepartmetId.HasValue)
            {
                query = query.Where(x => x.DepartmentId == DepartmetId.Value);
            }

            if (DesignationID.HasValue)
            {
                query = query.Where(x => x.DesignationId == DesignationID.Value);
            }

            if (!string.IsNullOrEmpty(AttendanceMonth) && !string.IsNullOrEmpty(AttendanceYear))
            {
                query = query.Include(at => at.EmployeeAttendances.Where(x =>
                    x.AttendanceMonth == AttendanceMonth && x.AttendanceYear == AttendanceYear));
            }

            query = query
                .Include(ctc => ctc.EmployeeCtcs)
                    .ThenInclude(ctcD => ctcD.EmployeeCtcDetails)
                    .ThenInclude(p => p.PayHead)
                    .ThenInclude(g => g.PayHeadGroup)
                .Include(bd => bd.EmployeeBankDetails)
                .Include(lp => lp.EmployeeLoanPayments)
                    .ThenInclude(lpl => lpl.Loan)
                    .ThenInclude(p => p.PayHead)
                    .ThenInclude(g => g.PayHeadGroup)
                .Include(lp => lp.EmployeeLoanPayments)
                    .ThenInclude(lpD => lpD.EmployeeLoanDues)
                    .ThenInclude(lpD => lpD.EmployeeLoanRecoveries)
                .AsNoTracking();

            return await query.ToListAsync();
        }



        //public async Task<List<Salary>> CreateBulkSalary(List<Salary> salary)
        //{
        //    foreach (var Data in salary)
        //    {
        //        var result = await _SD_NemoDbContext.AddAsync(Data);
        //        _SD_NemoDbContext.SaveChanges();
        //    }
        //    return salary;
        //}

        public async Task<Salary> CreateBulkSalary(Salary salary)
        {
            Log.Information("Entering CreateBulkSalary  in DAl from the database.");
            var result = await _SD_NemoDbContext.AddAsync(salary);
            _SD_NemoDbContext.SaveChanges();
            Log.Information("Exiting CreateBulkSalary in DAL", result);

            return salary;
        }

        public async Task<SalaryDetail> CreateSalaryDetail(SalaryDetail salaryDetails)
        {
            Log.Information("Entering CreateSalaryDetail  in DAl from the database.");
            var result = await _SD_NemoDbContext.AddAsync(salaryDetails);
                _SD_NemoDbContext.SaveChanges();
            Log.Information("Exiting CreateSalaryDetail in DAL", result);

            return salaryDetails;
        }


        public async Task<SalaryLoanRecovery> CreateBulkSalaryLoanRecovery(SalaryLoanRecovery salaryLoanRecoveries)
        {
            Log.Information("Entering CreateBulkSalaryLoanRecovery  in DAl from the database.");

            var result = await _SD_NemoDbContext.AddAsync(salaryLoanRecoveries);
                _SD_NemoDbContext.SaveChanges();
            Log.Information("Exiting CreateBulkSalaryLoanRecovery in DAL", result);

            return salaryLoanRecoveries;
        }


        public async Task<EmployeeLoanRecovery> CreateBulkEmployeeLoanRecovery(EmployeeLoanRecovery employeeLoanRecoveries)
        {
            Log.Information("Entering CreateBulkEmployeeLoanRecovery  in DAl from the database.");
            var result = await _SD_NemoDbContext.AddAsync(employeeLoanRecoveries);
                _SD_NemoDbContext.SaveChanges();

            Log.Information("Exiting CreateBulkEmployeeLoanRecovery in DAL", result);
            return employeeLoanRecoveries;
        }




        public async Task<EmployeeLoanPayment> LoanPaymentAndDueList(Guid? EmployeeID)
        {
            Log.Information("Entering LoanPaymentAndDueList  in DAl from the database.");
            var employeeLoanDue = await _SD_NemoDbContext.EmployeeLoanPayments
                 .Include(Eb => Eb.EmployeeBasicDetail)
                .Include(E => E.EmployeeLoanDues)
                 .Include(L => L.Loan)

                .FirstOrDefaultAsync(x => x.EmployeeId == EmployeeID);
            Log.Information("Exiting GetAttendencesAsync in DAL", employeeLoanDue);
            return employeeLoanDue;

        }

       


        public async Task<EmployeeLoanPayment> LoanPaymentAndDueListforDelete(Guid? EmployeeID, string Month, string Year)
        {
            Log.Information("Entering LoanPaymentAndDueList in DAL to retrieve data from the database.");

            // Convert the Month string to its numeric value
            var monthNames = new[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            int parsedMonth = Array.IndexOf(monthNames, Month) + 1;
            if (parsedMonth == 0)
            {
                throw new ArgumentException("Invalid month name provided.");
            }

            // Parse the Year to an integer
            if (!int.TryParse(Year, out int parsedYear))
            {
                throw new ArgumentException("Invalid year provided.");
            }

            // Query the database with the additional filter for DueDate
            var employeeLoanDue = await _SD_NemoDbContext.EmployeeLoanPayments
                .Include(eb => eb.EmployeeBasicDetail)
                .Include(e => e.EmployeeLoanDues.Where(due =>
                    due.DueDate.HasValue &&
                    due.DueDate.Value.Month == parsedMonth &&
                    due.DueDate.Value.Year == parsedYear))
                .Include(l => l.Loan)
                .FirstOrDefaultAsync(x => x.EmployeeId == EmployeeID);

            Log.Information("Exiting LoanPaymentAndDueList in DAL", employeeLoanDue);
            return employeeLoanDue;
        }








        public async Task<bool> UpdateColumnLoanPayment(Guid id, decimal? newValue)
        {
            var entity = await _SD_NemoDbContext.EmployeeLoanPayments.FirstOrDefaultAsync(e => e.EmployeeLoanPaymentId == id);
            if (entity == null)
            {
                return false; // Entity not found
            }

            // Update the specific column
            entity.Balance = newValue;

            // Save changes
            _SD_NemoDbContext.Entry(entity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UpdateColumnLoanDue(Guid id, string? newValue)
        {
            var entity = await _SD_NemoDbContext.EmployeeLoanDues.FirstOrDefaultAsync(e => e.EmployeeLoanDueId == id);
            if (entity == null)
            {
                return false; // Entity not found
            }

            // Update the specific column
            entity.Remarks = newValue;

            // Save changes
            _SD_NemoDbContext.Entry(entity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return true;
        }





        //SalaryFreezing.............x.................x.................x.................................x...................................x....................................x
        public async Task<SalaryFreezing> CreateSalaryFreezing(SalaryFreezing salaryFreezing)
        {
            var result = await _SD_NemoDbContext.AddAsync(salaryFreezing);
            _SD_NemoDbContext.SaveChanges();
            return salaryFreezing;
        }

        public List<SalaryFreezing> SalaryFreezingList()
        {
            var result = _SD_NemoDbContext;
            return result.SalaryFreezings
                .Include(C => C.Company).Include(B => B.CompanyBranch)
                .ToList();
        }

        public async Task<SalaryFreezing> SalaryFreezingById(Guid guidSalaryFreezingId)
        {

            var Salarydto = await _SD_NemoDbContext.SalaryFreezings
                 .Include(C => C.Company).Include(B => B.CompanyBranch)
                .FirstOrDefaultAsync(x => x.SalaryFreezingID == guidSalaryFreezingId);

            return Salarydto;

        }
        public async Task<SalaryFreezing> SalaryFreezingUpdate(SalaryFreezing salaryFreezing)
        {
            _SD_NemoDbContext.Entry(salaryFreezing).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return salaryFreezing;
        }

        public async Task<bool> DeleteSalaryFreezing(Guid guidSalaryFreezingId)
        {
            var salaryToDelet = await _SD_NemoDbContext.SalaryFreezings.FirstOrDefaultAsync(x => x.SalaryFreezingID == guidSalaryFreezingId);
            var result = _SD_NemoDbContext.SalaryFreezings.Remove(salaryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




    }
}
