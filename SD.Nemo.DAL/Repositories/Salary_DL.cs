using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Salary_DL : ISalary_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private IDbContextTransaction _transaction;

        public Salary_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public async Task<List<EmployeeBasicDetail>> SalaryEmployeeDetailList(Guid guidEmployeeId, string EmployeeCode, string AttendanceMonth, string Year)
        {
            var employees = await _SD_NemoDbContext.EmployeeBasicDetails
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

            // Apply ESI logic: If salary month is before first/second month, use old CTC for ESI
            foreach (var employee in employees)
            {
                // CompanyBranchId is a non-nullable Guid, so we just check if it's not empty and attendance month is provided
                if (employee.CompanyBranchId != Guid.Empty && !string.IsNullOrEmpty(AttendanceMonth))
                {
                    // Get ESI month limit for the branch
                    var esiMonthLimit = ESICalculationMonthLimitList(employee.CompanyBranchId).FirstOrDefault();
                    
                    if (esiMonthLimit != null)
                    {
                        // Check if current month matches first or second month
                        bool isLimitMonth = esiMonthLimit.FirstMonth.Equals(AttendanceMonth, StringComparison.OrdinalIgnoreCase) ||
                                           esiMonthLimit.SecondMonth.Equals(AttendanceMonth, StringComparison.OrdinalIgnoreCase);

                        if (!isLimitMonth)
                        {
                            // Before limit month: Use old CTC for ESI payheads, new CTC for others
                            var activeCtc = employee.EmployeeCtcs
                                .Where(c => c.Status == 1)
                                .OrderByDescending(c => c.EffectiveDate)
                                .FirstOrDefault();

                            var oldCtc = employee.EmployeeCtcs
                                .Where(c => c.Status == 0 && c.EmployeeCtcId != activeCtc?.EmployeeCtcId)
                                .OrderByDescending(c => c.EffectiveDate)
                                .FirstOrDefault();

                            if (activeCtc != null && oldCtc != null && oldCtc.EmployeeCtcDetails != null)
                            {
                                // Get ESI payheads from old CTC
                                var oldEsiDetails = oldCtc.EmployeeCtcDetails
                                    .Where(d => d.PayHead != null && 
                                           (d.PayHead.PayHeadName == "ESI_EE" || d.PayHead.PayHeadName == "ESI_ER"))
                                    .ToList();

                                if (oldEsiDetails.Any())
                                {
                                    // Remove ESI payheads from new CTC
                                    var newCtcDetails = activeCtc.EmployeeCtcDetails
                                        .Where(d => d.PayHead == null || 
                                               (d.PayHead.PayHeadName != "ESI_EE" && d.PayHead.PayHeadName != "ESI_ER"))
                                        .ToList();

                                    // Combine: new CTC details (non-ESI) + old CTC ESI details
                                    activeCtc.EmployeeCtcDetails = newCtcDetails.Concat(oldEsiDetails).ToList();
                                }
                            }
                        }
                        // If isLimitMonth is true, use new CTC as-is (ESI values will be 0)
                    }
                }
            }

            return employees;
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

        public async Task<List<Salary>> SalaryList(Guid? branchId, string? month, string? year)
        {
            var query = await _SD_NemoDbContext.Salaries
                .AsNoTracking()
                // Split into multiple queries to avoid cartesian explosion and huge result sets
                .AsSplitQuery()
                .Where(s =>
                    (!branchId.HasValue || s.BranchId == branchId.Value) &&
                    (string.IsNullOrEmpty(month) || s.Month == month) &&
                    (string.IsNullOrEmpty(year) || s.SalaryYear == year)
                )
                .Select(s => new Salary
                {
                    SalaryID = s.SalaryID,
                    EmployeeId = s.EmployeeId,
                    BranchId = s.BranchId,
                    Month = s.Month,
                    SalaryYear = s.SalaryYear,
                    MonthlySalaryAmount = s.MonthlySalaryAmount,
                    MonthlySalaryDeduction = s.MonthlySalaryDeduction,
                    MonthlySalaryNetAmount = s.MonthlySalaryNetAmount,

                    EmployeeBasicDetail = new EmployeeBasicDetail
                    {
                        EmployeeId = s.EmployeeBasicDetail.EmployeeId,
                        EmployeeCode = s.EmployeeBasicDetail.EmployeeCode,
                        PayCode = s.EmployeeBasicDetail.PayCode,
                        EmployeeFirstName = s.EmployeeBasicDetail.EmployeeFirstName,
                        EmployeeMiddleName = s.EmployeeBasicDetail.EmployeeMiddleName,
                        EmployeeLastName = s.EmployeeBasicDetail.EmployeeLastName,
                        DateOfJoining = s.EmployeeBasicDetail.DateOfJoining,
                        GroupLeader = s.EmployeeBasicDetail.GroupLeader,

                        Designation = new Designation
                        {
                            Id = s.EmployeeBasicDetail.DesignationId,
                            DesignationName = s.EmployeeBasicDetail.Designation.DesignationName
                        }
                    },

                    EmployeeBankDetail = new EmployeeBankDetail
                    {
                        Id = s.EmployeeBankDetailId ?? Guid.Empty,
                        Bank = s.EmployeeBankDetail.Bank,
                        AccountNumber = s.EmployeeBankDetail.AccountNumber,
                        Ifsccode = s.EmployeeBankDetail.Ifsccode,
                        AccountType = s.EmployeeBankDetail.AccountType,
                        IBANNumber = s.EmployeeBankDetail.IBANNumber,
                        AccountHolderName = s.EmployeeBankDetail.AccountHolderName,
                        BranchAddress = s.EmployeeBankDetail.BranchAddress,
                        BranchName = s.EmployeeBankDetail.BranchName
                    },

                    EmployeeAttendance = new EmployeeAttendance
                    {
                        EmployeeAttendanceId = s.EmployeeAttendanceId,
                        AttendanceMonth = s.EmployeeAttendance.AttendanceMonth,
                        AttendanceYear = s.EmployeeAttendance.AttendanceYear,
                        PresentDays = s.EmployeeAttendance.PresentDays,
                        Holidays = s.EmployeeAttendance.Holidays,
                        WeekOffDays = s.EmployeeAttendance.WeekOffDays,
                        CompOffDays = s.EmployeeAttendance.CompOffDays,
                        LeavesAvailed = s.EmployeeAttendance.LeavesAvailed,
                        AbsentDays = s.EmployeeAttendance.AbsentDays,
                        TotalDaysPayable = s.EmployeeAttendance.TotalDaysPayable
                    },

                    CompanyBranch = new CompanyBranch
                    {
                        Id = s.CompanyBranch.Id,
                        CompanyBranchName = s.CompanyBranch.CompanyBranchName,
                        Currency = new Currency
                        {
                            Id = s.CompanyBranch.Currency.Id,
                            CurrencyName = s.CompanyBranch.Currency.CurrencyName,
                            CurrencySymbol = s.CompanyBranch.Currency.CurrencySymbol
                        }
                    },

                    SalaryDetails = s.SalaryDetails.Select(sd => new SalaryDetail
                    {
                        SalaryDetailId = sd.SalaryDetailId,
                        SalaryID = sd.SalaryID,
                        PayHeadId = sd.PayHeadId,
                        Amount = sd.Amount,
                        EmployeeCtcDetailId = sd.EmployeeCtcDetailId,
                        PayHead = new PayHead
                        {
                            PayHeadId = sd.PayHead.PayHeadId,
                            SerialNumber = sd.PayHead.SerialNumber,
                            PayHeadName = sd.PayHead.PayHeadName,
                            PayHeadDisplayName = sd.PayHead.PayHeadDisplayName,
                            PayHeadFrequency = sd.PayHead.PayHeadFrequency,
                            PayHeadType = sd.PayHead.PayHeadType,
                            EligibilityMaxSalaryLimit = sd.PayHead.EligibilityMaxSalaryLimit,
                            EligibilityMinSalaryLimit = sd.PayHead.EligibilityMinSalaryLimit,
                            MinSalaryAmt = sd.PayHead.MaxSalaryAmt,
                            MaxSalaryAmt = sd.PayHead.MaxSalaryAmt,
                            PayHeadMaxAmount = sd.PayHead.PayHeadMaxAmount,
                            IsIncludeInCTC = sd.PayHead.IsIncludeInCTC,
                            IncludeInSalarySlip = sd.PayHead.IncludeInSalarySlip,
                            IsOverrideAtCompanyLevel = sd.PayHead.IsOverrideAtCompanyLevel,
                            PayHeadMaxSalaryAmountAsPerCompany = sd.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                            IsOverrideAtEmployeeLevel = sd.PayHead.IsOverrideAtEmployeeLevel,
                            PayHeadMaxSalaryAmountEmployee = sd.PayHead.PayHeadMaxSalaryAmountEmployee,
                            Status = sd.PayHead.Status,

                            PayHeadGroup = new PayHeadGroup
                            {
                                PayHeadGroupId = sd.PayHead.PayHeadGroup.PayHeadGroupId,
                                SerialNumber = sd.PayHead.SerialNumber,
                                PayHeadGroupName = sd.PayHead.PayHeadGroup.PayHeadGroupName,
                                RoundedOff = sd.PayHead.PayHeadGroup.RoundedOff,
                                EffectiveDate = sd.PayHead.PayHeadGroup.EffectiveDate,
                            }
                        },
                        EmployeeCtcDetail = sd.EmployeeCtcDetail == null ? null : new EmployeeCtcDetail
                        {
                            EmployeeCtcDetailId = sd.EmployeeCtcDetailId,
                            Value = sd.EmployeeCtcDetail.Value,
                            PayHeadId = sd.EmployeeCtcDetail.PayHeadId,
                            Status = sd.EmployeeCtcDetail.Status,
                        }
                    }).ToList(),

                    SalaryLoanRecoveries = s.SalaryLoanRecoveries.Select(lr => new SalaryLoanRecovery
                    {
                        SalaryLoanRecoveryId = lr.SalaryLoanRecoveryId,
                        EmployeeLoanRecoveryId = lr.EmployeeLoanRecoveryId,
                        EmployeeLoanRecovery = new EmployeeLoanRecovery
                        {
                            EmployeeLoanRecoveryId = lr.EmployeeLoanRecoveryId,
                            ModeOfPayment = lr.EmployeeLoanRecovery.ModeOfPayment,
                            AmountRecovered = lr.EmployeeLoanRecovery.AmountRecovered,
                            InstrumentTransactionNo = lr.EmployeeLoanRecovery.InstrumentTransactionNo,
                            TransactionSource = lr.EmployeeLoanRecovery.TransactionSource,
                            Remarks = lr.EmployeeLoanRecovery.Remarks,
                            DateOfReceipt = lr.EmployeeLoanRecovery.DateOfReceipt,

                            EmployeeLoanDue = new EmployeeLoanDue
                            {
                                EmployeeLoanDueId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanDueId,
                                InstallmentAmountDue = lr.EmployeeLoanRecovery.EmployeeLoanDue.InstallmentAmountDue,
                                InterestAmountDue = lr.EmployeeLoanRecovery.EmployeeLoanDue.InterestAmountDue,
                                DueDate = lr.EmployeeLoanRecovery.EmployeeLoanDue.DueDate,
                                ModeOfPayment = lr.EmployeeLoanRecovery.EmployeeLoanDue.ModeOfPayment,
                                Remarks = lr.EmployeeLoanRecovery.EmployeeLoanDue.Remarks,
                                EmployeeLoanPayementId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayementId,

                                EmployeeLoanPayment = new EmployeeLoanPayment
                                {
                                    EmployeeLoanPaymentId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.EmployeeLoanPaymentId,
                                    LoanAmount = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.LoanAmount,
                                    InterestAmount = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.InterestAmount,
                                    DeductFromSalary = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.DeductFromSalary,
                                    InstallmentAmount = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.InstallmentAmount,
                                    LoanTenure = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.LoanTenure,
                                    DateofPayment = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.DateofPayment,
                                    EMIStartdate = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.EMIStartdate,
                                    EMIEnddate = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.EMIEnddate,
                                    Balance = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Balance,
                                    LoanStatus = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.LoanStatus,

                                    Loan = new Loan
                                    {
                                        LoanId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.LoanId,
                                        LoanName = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.LoanName,
                                        InterestType = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.InterestType,
                                        InterestRate = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.InterestRate,
                                    }
                                }
                            }
                        }
                    }).ToList()

                }).ToListAsync();

            return query;
        }

        public async Task<Salary> SalaryById(Guid guidSalaryId)
        {

            // Split queries avoid cartesian explosion that was duplicating SalaryDetails
            var Salarydto = await _SD_NemoDbContext.Salaries
                       .AsNoTracking()
                       .AsSplitQuery()
                    .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                    .Include(B => B.EmployeeBankDetail)
                    .Include(A => A.EmployeeAttendance)
                    .Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency)
                    .Include(Sd => Sd.SalaryDetails)
                        .ThenInclude(P => P.PayHead)
                            .ThenInclude(G => G.PayHeadGroup)
                    .Include(Sd => Sd.SalaryDetails)
                        .ThenInclude(Ec => Ec.EmployeeCtcDetail)
                            .ThenInclude(ctc => ctc.EmployeeCtc) // surface CTC (with EffectiveDate) used for this salary
                    .Include(Sl => Sl.SalaryLoanRecoveries)
                        .ThenInclude(El => El.EmployeeLoanRecovery)
                            .ThenInclude(D => D.EmployeeLoanDue)
                                .ThenInclude(P => P.EmployeeLoanPayment)
                                    .ThenInclude(L => L.Loan)
                                        .ThenInclude(P => P.PayHead)
                .FirstOrDefaultAsync(x => x.SalaryID == guidSalaryId);

            if (Salarydto != null && !string.IsNullOrWhiteSpace(Salarydto.Month) && !string.IsNullOrWhiteSpace(Salarydto.SalaryYear))
            {
                // Keep only CTC (and its salary details) effective for the salary month/year
                var monthNumber = DateTime.TryParseExact(Salarydto.Month, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedMonth)
                    ? parsedMonth.Month
                    : DateTime.Now.Month; // fallback to avoid crash; data issue
                var yearNumber = int.TryParse(Salarydto.SalaryYear, out var parsedYear) ? parsedYear : DateTime.Now.Year;
                var salaryPeriod = new DateTime(yearNumber, monthNumber, 1);

                var activeCtc = Salarydto.SalaryDetails?
                    .Select(sd => sd.EmployeeCtcDetail?.EmployeeCtc)
                    .Where(ctc => ctc != null && ctc.EffectiveDate <= salaryPeriod)
                    // Prefer active CTC (Status == 1) for the period; otherwise fallback to latest effective
                    .OrderByDescending(ctc => ctc.Status == 1)
                    .ThenByDescending(ctc => ctc.EffectiveDate)
                    .FirstOrDefault();

                if (activeCtc != null)
                {
                    Salarydto.SalaryDetails = Salarydto.SalaryDetails
                        .Where(sd => sd.EmployeeCtcDetail?.EmployeeCtc?.EmployeeCtcId == activeCtc.EmployeeCtcId)
                        .ToList();
                }
            }

            return Salarydto;

        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            _transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();
            return _transaction;
        }

        public async Task CommitTransactionAsync() => await _transaction?.CommitAsync();
        public async Task RollbackTransactionAsync() => await _transaction?.RollbackAsync();
        public async Task<Salary> SalaryByEmployeeIdandMonth(Guid? guidEmployeeId, string? month, string Year)
        {
            Log.Information("Entering SalaryByEmployeeIdandMonth  in DAl from the database.");
            var salary = await _SD_NemoDbContext.Salaries
            .AsNoTracking()
            .Include(s => s.SalaryLoanRecoveries)
                .ThenInclude(sl => sl.EmployeeLoanRecovery)
            .Where(s => s.EmployeeId == guidEmployeeId && s.Month == month && s.SalaryYear == Year)
            .FirstOrDefaultAsync();
            Log.Information("Successfully retrieved salary data for EmployeeId: {EmployeeId} and Month: {Month}.", guidEmployeeId, month);
            Log.Information("Exiting SalaryByEmployeeIdandMonth in DAL");
            return salary;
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
        public async Task<List<Salary>> SalaryPaySlipList(Guid employeeId, string month, string salaryYear)
        {
            var salaries = await _SD_NemoDbContext.Salaries
                .AsNoTracking()
                .AsSplitQuery()
                .Where(s => s.EmployeeId == employeeId
                 && (string.IsNullOrEmpty(month) || s.Month == month)
                 && (string.IsNullOrEmpty(salaryYear) || s.SalaryYear == salaryYear))

                .Select(s => new Salary
                {
                    SalaryID = s.SalaryID,
                    EmployeeId = s.EmployeeId,
                    BranchId = s.BranchId,
                    Month = s.Month,
                    SalaryYear = s.SalaryYear,
                    MonthlySalaryAmount = s.MonthlySalaryAmount,
                    MonthlySalaryDeduction = s.MonthlySalaryDeduction,
                    MonthlySalaryNetAmount = s.MonthlySalaryNetAmount,
                    EmployeeBankDetailId = s.EmployeeBankDetailId,

                    EmployeeBasicDetail = new EmployeeBasicDetail
                    {
                        EmployeeId = s.EmployeeBasicDetail.EmployeeId,
                        EmployeeCode = s.EmployeeBasicDetail.EmployeeCode,
                        PayCode = s.EmployeeBasicDetail.PayCode,
                        EmployeeFirstName = s.EmployeeBasicDetail.EmployeeFirstName,
                        EmployeeMiddleName = s.EmployeeBasicDetail.EmployeeMiddleName,
                        EmployeeLastName = s.EmployeeBasicDetail.EmployeeLastName,
                        DateOfJoining = s.EmployeeBasicDetail.DateOfJoining,
                        GroupLeader = s.EmployeeBasicDetail.GroupLeader,
                        Designation = new Designation
                        {
                            Id = s.EmployeeBasicDetail.DesignationId,
                            DesignationName = s.EmployeeBasicDetail.Designation.DesignationName
                        },
                        Department = new Department
                        {
                            DepartmentId = s.EmployeeBasicDetail.DepartmentId,
                            DepartmentName = s.EmployeeBasicDetail.Department.DepartmentName
                        },
                        EmployeeIdentificationProofs = s.EmployeeBasicDetail.EmployeeIdentificationProofs
                            .Select(p => new EmployeeIdentificationProof
                            {
                                EmployeeIdentificationProofId = p.EmployeeIdentificationProofId,
                                EmployeeIdentificationType = p.EmployeeIdentificationType,
                                EmployeeIdentificationNo = p.EmployeeIdentificationNo
                            }).ToList(),
                        EmployeeStatutoryIdentityNo = s.EmployeeBasicDetail.EmployeeStatutoryIdentityNo
                        .Select(x => new EmployeeStatutoryIdentityNo
                        {
                            Id = x.Id,
                            EmployeePanno = x.EmployeePanno,
                            EmployeePfno = x.EmployeePfno,
                            EmployeeUanno = x.EmployeeUanno,
                            TDSRegime = x.TDSRegime,
                            EmployeeEsino = x.EmployeeEsino
                        }).ToList(),
                        EmployeeFamilyDetails = s.EmployeeBasicDetail.EmployeeFamilyDetails
                            .Select(f => new EmployeeFamilyDetail
                            {
                                EmployeeFamilyId = f.EmployeeFamilyId,
                                MemberName = f.MemberName,
                                MemberRelation = f.MemberRelation,
                                MemberDob = f.MemberDob
                            }).ToList()
                    },

                    EmployeeBankDetail = s.EmployeeBankDetailId.HasValue
                        ? new EmployeeBankDetail
                        {
                            Id = s.EmployeeBankDetailId.Value,
                            Bank = s.EmployeeBankDetail.Bank,
                            AccountNumber = s.EmployeeBankDetail.AccountNumber,
                            Ifsccode = s.EmployeeBankDetail.Ifsccode,
                            AccountType = s.EmployeeBankDetail.AccountType,
                            IBANNumber = s.EmployeeBankDetail.IBANNumber,
                            AccountHolderName = s.EmployeeBankDetail.AccountHolderName,
                            BranchAddress = s.EmployeeBankDetail.BranchAddress,
                            BranchName = s.EmployeeBankDetail.BranchName,
                            PaymentType = s.EmployeeBankDetail.PaymentType,
                        }
                        : s.EmployeeBasicDetail.EmployeeBankDetails.Any()
                            ? s.EmployeeBasicDetail.EmployeeBankDetails.Select(bd => new EmployeeBankDetail
                            {
                                Id = bd.Id,
                                Bank = bd.Bank,
                                AccountNumber = bd.AccountNumber,
                                Ifsccode = bd.Ifsccode,
                                AccountType = bd.AccountType,
                                IBANNumber = bd.IBANNumber,
                                AccountHolderName = bd.AccountHolderName,
                                BranchAddress = bd.BranchAddress,
                                BranchName = bd.BranchName,
                                PaymentType = bd.PaymentType
                            }).FirstOrDefault()
                            : new EmployeeBankDetail { Id = Guid.Empty },

                    EmployeeAttendance = new EmployeeAttendance
                    {
                        EmployeeAttendanceId = s.EmployeeAttendanceId,
                        AttendanceMonth = s.EmployeeAttendance.AttendanceMonth,
                        AttendanceYear = s.EmployeeAttendance.AttendanceYear,
                        PresentDays = s.EmployeeAttendance.PresentDays,
                        Holidays = s.EmployeeAttendance.Holidays,
                        WeekOffDays = s.EmployeeAttendance.WeekOffDays,
                        CompOffDays = s.EmployeeAttendance.CompOffDays,
                        LeavesAvailed = s.EmployeeAttendance.LeavesAvailed,
                        AbsentDays = s.EmployeeAttendance.AbsentDays,
                        TotalDaysPayable = s.EmployeeAttendance.TotalDaysPayable
                    },


                    CompanyBranch = new CompanyBranch
                    {
                        Id = s.CompanyBranch.Id,
                        CompanyBranchName = s.CompanyBranch.CompanyBranchName,
                        Currency = new Currency
                        {
                            Id = s.CompanyBranch.Currency.Id,
                            CurrencyName = s.CompanyBranch.Currency.CurrencyName,
                            CurrencySymbol = s.CompanyBranch.Currency.CurrencySymbol
                        },
                        Company = new Company
                        {
                            CompanyId = s.CompanyBranch.Company.CompanyId,
                            CompanyName = s.CompanyBranch.Company.CompanyName,
                            Companylogo = s.CompanyBranch.Company.Companylogo,

                        },


                        BranchAddressDetails = s.CompanyBranch.BranchAddressDetails
                        .Select(b => new BranchAddressDetail
                        {
                            Id = b.Id,
                            AddressLine = b.AddressLine,
                            PinCode = b.PinCode,
                            CountryId = b.CountryId,
                            StateId = b.StateId,
                            CityId = b.CityId,
                            Country = b.Country != null ? new Location
                            {
                                Id = b.Country.Id,
                                LocationName = b.Country.LocationName
                            } : null,
                            State = b.State != null ? new Location
                            {
                                Id = b.State.Id,
                                LocationName = b.State.LocationName
                            } : null,
                            City = b.City != null ? new Location
                            {
                                Id = b.City.Id,
                                LocationName = b.City.LocationName
                            } : null
                        }).ToList()


                    },

                    SalaryDetails = s.SalaryDetails.Select(sd => new SalaryDetail
                    {
                        SalaryDetailId = sd.SalaryDetailId,
                        SalaryID = sd.SalaryID,
                        PayHeadId = sd.PayHeadId,
                        Amount = sd.Amount,
                        EmployeeCtcDetailId = sd.EmployeeCtcDetailId,

                        PayHead = new PayHead
                        {

                            PayHeadId = sd.PayHead.PayHeadId,
                            SerialNumber = sd.PayHead.SerialNumber,
                            PayHeadName = sd.PayHead.PayHeadName,
                            PayHeadDisplayName = sd.PayHead.PayHeadDisplayName,
                            PayHeadFrequency = sd.PayHead.PayHeadFrequency,
                            PayHeadType = sd.PayHead.PayHeadType,
                            EligibilityMaxSalaryLimit = sd.PayHead.EligibilityMaxSalaryLimit,
                            EligibilityMinSalaryLimit = sd.PayHead.EligibilityMinSalaryLimit,
                            MinSalaryAmt = sd.PayHead.MaxSalaryAmt,
                            MaxSalaryAmt = sd.PayHead.MaxSalaryAmt,
                            PayHeadMaxAmount = sd.PayHead.PayHeadMaxAmount,
                            IsIncludeInCTC = sd.PayHead.IsIncludeInCTC,
                            IncludeInSalarySlip = sd.PayHead.IncludeInSalarySlip,
                            IsOverrideAtCompanyLevel = sd.PayHead.IsOverrideAtCompanyLevel,
                            PayHeadMaxSalaryAmountAsPerCompany = sd.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                            IsOverrideAtEmployeeLevel = sd.PayHead.IsOverrideAtEmployeeLevel,
                            PayHeadMaxSalaryAmountEmployee = sd.PayHead.PayHeadMaxSalaryAmountEmployee,
                            Status = sd.PayHead.Status,



                            PayHeadGroup = new PayHeadGroup
                            {
                                PayHeadGroupId = sd.PayHead.PayHeadGroup.PayHeadGroupId,
                                SerialNumber = sd.PayHead.PayHeadGroup.SerialNumber,
                                PayHeadGroupName = sd.PayHead.PayHeadGroup.PayHeadGroupName,
                                RoundedOff = sd.PayHead.PayHeadGroup.RoundedOff,
                                EffectiveDate = sd.PayHead.PayHeadGroup.EffectiveDate,


                            }
                        },
                        EmployeeCtcDetail = new EmployeeCtcDetail
                        {
                            // CTC = sd.EmployeeCtcDetail.CTC
                            EmployeeCtcDetailId = sd.EmployeeCtcDetailId,
                            Value = sd.EmployeeCtcDetail.Value,
                            PayHeadId = sd.EmployeeCtcDetail.PayHeadId,
                            Status = sd.EmployeeCtcDetail.Status,
                        }
                    }).ToList(),

                    SalaryLoanRecoveries = s.SalaryLoanRecoveries.Select(lr => new SalaryLoanRecovery
                    {
                        SalaryLoanRecoveryId = lr.SalaryLoanRecoveryId,
                        EmployeeLoanRecoveryId = lr.EmployeeLoanRecoveryId,

                        EmployeeLoanRecovery = new EmployeeLoanRecovery
                        {
                            EmployeeLoanRecoveryId = lr.EmployeeLoanRecoveryId,
                            ModeOfPayment = lr.EmployeeLoanRecovery.ModeOfPayment,
                            AmountRecovered = lr.EmployeeLoanRecovery.AmountRecovered,
                            InstrumentTransactionNo = lr.EmployeeLoanRecovery.InstrumentTransactionNo,
                            TransactionSource = lr.EmployeeLoanRecovery.TransactionSource,
                            Remarks = lr.EmployeeLoanRecovery.Remarks,
                            DateOfReceipt = lr.EmployeeLoanRecovery.DateOfReceipt,

                            EmployeeLoanDue = new EmployeeLoanDue
                            {
                                EmployeeLoanDueId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanDueId,
                                InstallmentAmountDue = lr.EmployeeLoanRecovery.EmployeeLoanDue.InstallmentAmountDue,
                                InterestAmountDue = lr.EmployeeLoanRecovery.EmployeeLoanDue.InterestAmountDue,
                                DueDate = lr.EmployeeLoanRecovery.EmployeeLoanDue.DueDate,
                                ModeOfPayment = lr.EmployeeLoanRecovery.EmployeeLoanDue.ModeOfPayment,
                                Remarks = lr.EmployeeLoanRecovery.EmployeeLoanDue.Remarks,
                                EmployeeLoanPayementId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayementId,

                                EmployeeLoanPayment = new EmployeeLoanPayment
                                {
                                    EmployeeLoanPaymentId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.EmployeeLoanPaymentId,
                                    LoanAmount = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.LoanAmount,
                                    InterestAmount = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.InterestAmount,
                                    DeductFromSalary = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.DeductFromSalary,
                                    InstallmentAmount = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.InstallmentAmount,
                                    LoanTenure = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.LoanTenure,
                                    DateofPayment = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.DateofPayment,
                                    EMIStartdate = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.EMIStartdate,
                                    EMIEnddate = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.EMIEnddate,
                                    Balance = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Balance,
                                    LoanStatus = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.LoanStatus,

                                    // PaymentDate = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.PaymentDate,

                                    Loan = new Loan
                                    {
                                        LoanId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.LoanId,
                                        LoanName = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.LoanName,
                                        InterestType = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.InterestType,
                                        InterestRate = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.InterestRate,

                                        PayHead = new PayHead
                                        {
                                            PayHeadName = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.PayHead.PayHeadName
                                        }
                                    }
                                }
                            }
                        }
                    }).ToList()
                })
                .ToListAsync();

            return salaries;
        }

        public async Task<List<Salary>> GetActiveSalaryRecords(Guid employeeId, string month, string year)
        {
            var salaries = await _SD_NemoDbContext.Salaries
                .AsNoTracking()
                .Where(s => s.EmployeeId == employeeId
                 && s.Month == month
                 && s.SalaryYear == year)
                .Select(s => new Salary
                {
                    SalaryID = s.SalaryID,
                    EmployeeId = s.EmployeeId,
                    UtilityFinancialYearId = s.UtilityFinancialYearId,
                    Month = s.Month,
                    SalaryYear = s.SalaryYear,
                    MonthlySalaryAmount = s.MonthlySalaryAmount,
                    MonthlySalaryDeduction = s.MonthlySalaryDeduction,
                    MonthlySalaryNetAmount = s.MonthlySalaryNetAmount,
                    TotalSalary = s.TotalSalary,
                    BranchId = s.BranchId,
                    EmployeeAttendanceId = s.EmployeeAttendanceId,
                    EmployeeBankDetailId = s.EmployeeBankDetailId,
                    MinimumWagesCategoryId = s.MinimumWagesCategoryId,
                    SalaryDetails = s.SalaryDetails.Select(sd => new SalaryDetail
                    {
                        SalaryDetailId = sd.SalaryDetailId,
                        SalaryID = sd.SalaryID,
                        PayHeadId = sd.PayHeadId,
                        Amount = sd.Amount,
                        EmployeeCtcDetailId = sd.EmployeeCtcDetailId,
                        PayHead = new PayHead
                        {
                            PayHeadId = sd.PayHead.PayHeadId,
                            PayHeadName = sd.PayHead.PayHeadName,
                            PayHeadDisplayName = sd.PayHead.PayHeadDisplayName,
                            PayHeadType = sd.PayHead.PayHeadType
                        }
                    }).ToList(),
                    SalaryLoanRecoveries = s.SalaryLoanRecoveries.Select(slr => new SalaryLoanRecovery
                    {
                        SalaryLoanRecoveryId = slr.SalaryLoanRecoveryId,
                        EmployeeLoanRecoveryId = slr.EmployeeLoanRecoveryId,
                        SalaryID = slr.SalaryID
                    }).ToList()
                })
                .ToListAsync();

            return salaries;
        }

        public List<ESICalculationMonthLimit> ESICalculationMonthLimitList(Guid? branchId)
        {
            return _SD_NemoDbContext.ESICalculationMonthLimits
                .Where(x => x.BranchID == branchId && x.Status == 1)
                .ToList();
        }






        public async Task UpdateESIForHighSalaryEmployeesAsync()
        {
            var esiLimits = await _SD_NemoDbContext.PayHeads
                .Where(p => p.PayHeadName == "ESI_EE" || p.PayHeadName == "ESI_ER")
                .Select(p => new { p.PayHeadName, p.EligibilityMaxSalaryLimit })
                .ToListAsync();

            decimal esiEELimit = 0;
            decimal esiERLimit = 0;

            var esiEE = esiLimits.FirstOrDefault(x => x.PayHeadName == "ESI_EE")?.EligibilityMaxSalaryLimit;
            var esiER = esiLimits.FirstOrDefault(x => x.PayHeadName == "ESI_ER")?.EligibilityMaxSalaryLimit;

            decimal.TryParse(esiEE, out esiEELimit);
            decimal.TryParse(esiER, out esiERLimit);

            var filteredEmployees = await _SD_NemoDbContext.EmployeeCtcs
                .Where(e => e.Status == 1)
                .Include(e => e.EmployeeCtcDetails)
                    .ThenInclude(d => d.PayHead)
                .Where(e =>
                    e.EmployeeCtcDetails.Any(d =>
                        (d.PayHead.PayHeadName == "ESI_EE" && e.MonthlyCtcAmount >= esiEELimit) ||
                        (d.PayHead.PayHeadName == "ESI_ER" && e.MonthlyCtcAmount >= esiERLimit)
                    )
                )
                .ToListAsync();


            foreach (var employee in filteredEmployees)
            {
                foreach (var item in employee.EmployeeCtcDetails)
                {
                    if (item.PayHead.PayHeadName == "ESI_EE" && employee.MonthlyCtcAmount >= esiEELimit)
                        item.Value = 0;

                    if (item.PayHead.PayHeadName == "ESI_ER" && employee.MonthlyCtcAmount >= esiERLimit)
                        item.Value = 0;
                }

                _SD_NemoDbContext.Entry(employee).State = EntityState.Modified;
            }

            await _SD_NemoDbContext.SaveChangesAsync();
        }



















        /// <summary>
        /// Retrieves employee details for bulk salary creation with ESI calculation logic.
        /// ESI Logic: 
        /// - New CTCs created by users have ESI values as 0
        /// - Before the first/second month (from ESICalculationMonthLimit): ESI values from old CTCs are used
        /// - On or after the first/second month: ESI values are not calculated (new CTC has ESI = 0)
        /// </summary>
        /// <param name="BranchID">Optional branch ID to filter employees</param>
        /// <param name="DepartmetId">Optional department ID to filter employees</param>
        /// <param name="DesignationID">Optional designation ID to filter employees</param>
        /// <param name="AttendanceMonth">Month name (e.g., "January") for salary creation</param>
        /// <param name="AttendanceYear">Year for salary creation</param>
        /// <returns>List of employee basic details with CTC information adjusted for ESI calculation</returns>
        public async Task<List<EmployeeBasicDetail>> SalaryBulkList(
         Guid? BranchID,
         Guid? DepartmetId,
         Guid? DesignationID,
         string AttendanceMonth,
         string AttendanceYear)
        {
            // Month name to number mapping for date calculations
            var monthMapping = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "January", 1 },
                { "February", 2 },
                { "March", 3 },
                { "April", 4 },
                { "May", 5 },
                { "June", 6 },
                { "July", 7 },
                { "August", 8 },
                { "September", 9 },
                { "October", 10 },
                { "November", 11 },
                { "December", 12 }
            };

            // Convert month name to numeric value for date comparisons
            int? attendanceMonthNumber = !string.IsNullOrEmpty(AttendanceMonth) && monthMapping.ContainsKey(AttendanceMonth)
                ? monthMapping[AttendanceMonth]
                : null;
            
            // Convert year string to integer
            int? attendanceYearNumber = !string.IsNullOrEmpty(AttendanceYear) ? int.Parse(AttendanceYear) : null;

            // Build base query to filter employees based on input parameters
            var employeeQuery = _SD_NemoDbContext.EmployeeBasicDetails
                .Where(e =>
                    (!BranchID.HasValue || e.CompanyBranchId == BranchID.Value) &&
                    (!DepartmetId.HasValue || e.DepartmentId == DepartmetId.Value) &&
                    (!DesignationID.HasValue || e.DesignationId == DesignationID.Value) &&
                    e.EmployeeCtcs.Any()); // Only include employees who have CTC records

            // Further filter by attendance month and year if provided
            if (attendanceMonthNumber.HasValue && attendanceYearNumber.HasValue)
            {
                employeeQuery = employeeQuery.Where(e => e.EmployeeAttendances
                    .Any(a => a.AttendanceMonth == AttendanceMonth && a.AttendanceYear == AttendanceYear));
            }

            // Project employee data with all related entities (bank details, PF, loans, attendance, CTC)
            // Note: We're creating new objects here, so we can modify them later for ESI logic
            var result = await employeeQuery
                .Select(e => new EmployeeBasicDetail
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeFirstName = e.EmployeeFirstName,
                    EmployeeLastName = e.EmployeeLastName,
                    CompanyBranchId = e.CompanyBranchId,
                    DepartmentId = e.DepartmentId,
                    DesignationId = e.DesignationId,
                    MinimumWagesCategoryId = e.MinimumWagesCategoryId,

                    // Employee Bank Details - map all bank details for the employee
                    EmployeeBankDetails = e.EmployeeBankDetails.Select(b => new EmployeeBankDetail
                    {
                        Id = b.Id,
                        Bank = b.Bank,
                        AccountNumber = b.AccountNumber,
                        BranchName = b.BranchName,
                        Ifsccode = b.Ifsccode,
                        EmployeeId = b.EmployeeId,
                        AccountHolderName = b.AccountHolderName,
                        Status = b.Status,
                    }).ToList(),

                    // Employee PF Details - map PF contribution settings
                    EmployeePfDetails = e.EmployeePfDetails.Select(c => new EmployeePfDetail
                    {
                        Id = c.Id,
                        EmployeeContributionCalculate = c.EmployeeContributionCalculate,
                        EmployerContributionCalculate = c.EmployerContributionCalculate,
                        PfCalculationOn = c.PfCalculationOn
                    }).ToList(),

                    // Employee Loan Payments - map loan payments and filter dues by attendance month/year
                    EmployeeLoanPayments = e.EmployeeLoanPayments
                        .Select(lp => new EmployeeLoanPayment
                        {
                            EmployeeLoanPaymentId = lp.EmployeeLoanPaymentId,
                            LoanAmount = lp.LoanAmount,
                            InterestAmount = lp.InterestAmount,
                            DeductFromSalary = lp.DeductFromSalary,
                            InstallmentAmount = lp.InstallmentAmount,
                            LoanTenure = lp.LoanTenure,
                            DateofPayment = lp.DateofPayment,
                            EMIStartdate = lp.EMIStartdate,
                            EMIEnddate = lp.EMIEnddate,
                            Balance = lp.Balance,
                            LoanStatus = lp.LoanStatus,
                            Loan = new Loan
                            {
                                LoanId = lp.LoanId,
                                LoanName = lp.Loan.LoanName,
                                InterestType = lp.Loan.InterestType,
                                InterestRate = lp.Loan.InterestRate,
                                PerquisitesRate = lp.Loan.PerquisitesRate,
                                Status = lp.Loan.Status,
                                PayHead = new PayHead
                                {
                                    PayHeadId = lp.Loan.PayHead.PayHeadId,
                                    PayHeadName = lp.Loan.PayHead.PayHeadName,
                                    PayHeadDisplayName = lp.Loan.PayHead.PayHeadDisplayName,
                                    PayHeadFrequency = lp.Loan.PayHead.PayHeadFrequency,
                                    PayHeadType = lp.Loan.PayHead.PayHeadType,
                                    EligibilityMaxSalaryLimit = lp.Loan.PayHead.EligibilityMaxSalaryLimit,
                                    EligibilityMinSalaryLimit = lp.Loan.PayHead.EligibilityMinSalaryLimit,
                                    MinSalaryAmt = lp.Loan.PayHead.MaxSalaryAmt,
                                    MaxSalaryAmt = lp.Loan.PayHead.MaxSalaryAmt,
                                    PayHeadMaxAmount = lp.Loan.PayHead.PayHeadMaxAmount,
                                    IsIncludeInCTC = lp.Loan.PayHead.IsIncludeInCTC,
                                    IsOverrideAtCompanyLevel = lp.Loan.PayHead.IsOverrideAtCompanyLevel,
                                    PayHeadMaxSalaryAmountAsPerCompany = lp.Loan.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                                    IsOverrideAtEmployeeLevel = lp.Loan.PayHead.IsOverrideAtEmployeeLevel,
                                    PayHeadMaxSalaryAmountEmployee = lp.Loan.PayHead.PayHeadMaxSalaryAmountEmployee,
                                    Status = lp.Loan.PayHead.Status,
                                    PayHeadGroup = new PayHeadGroup
                                    {
                                        PayHeadGroupId = lp.Loan.PayHead.PayHeadGroup.PayHeadGroupId,
                                        PayHeadGroupName = lp.Loan.PayHead.PayHeadGroup.PayHeadGroupName,
                                        RoundedOff = lp.Loan.PayHead.PayHeadGroup.RoundedOff,
                                        EffectiveDate = lp.Loan.PayHead.PayHeadGroup.EffectiveDate,
                                    }
                                }
                            },
                            // Filter loan dues to only include those due in the attendance month/year
                            EmployeeLoanDues = lp.EmployeeLoanDues
                                .Where(due => due.DueDate.HasValue &&
                                              attendanceMonthNumber.HasValue &&
                                              attendanceYearNumber.HasValue &&
                                              due.DueDate.Value.Month == attendanceMonthNumber.Value &&
                                              due.DueDate.Value.Year == attendanceYearNumber.Value)
                                .Select(due => new EmployeeLoanDue
                                {
                                    EmployeeLoanDueId = due.EmployeeLoanDueId,
                                    InstallmentAmountDue = due.InstallmentAmountDue,
                                    InterestAmountDue = due.InterestAmountDue,
                                    DueDate = due.DueDate,
                                    ModeOfPayment = due.ModeOfPayment,
                                    Remarks = due.Remarks,
                                    EmployeeLoanPayementId = due.EmployeeLoanPayementId,
                                }).ToList()
                        }).ToList(),

                    // Employee Attendance - filter by attendance month and year
                    EmployeeAttendances = e.EmployeeAttendances
                        .Where(a => a.AttendanceMonth == AttendanceMonth && a.AttendanceYear == AttendanceYear)
                        .Select(a => new EmployeeAttendance
                        {
                            EmployeeAttendanceId = a.EmployeeAttendanceId,
                            LeaveYearId = a.LeaveYearId,
                            AttendanceMonth = a.AttendanceMonth,
                            AttendanceYear = a.AttendanceYear,
                            PresentDays = a.PresentDays,
                            AbsentDays = a.AbsentDays,
                            Holidays = a.Holidays,
                            WeekOffDays = a.WeekOffDays,
                            LeavesAvailed = a.LeavesAvailed,
                            NormalDayOvertime = a.NormalDayOvertime,
                            WeekOfDayOvetime = a.WeekOfDayOvetime,
                            TotalDaysPayable = a.TotalDaysPayable,
                        }).ToList(),

                    // Employee CTC and related details - map all CTCs with their details and payhead information
                    // We need to fetch both active and inactive CTCs to apply ESI logic, but only return active ones
                    // Fetch all CTCs (both active and inactive) for ESI logic processing
                    EmployeeCtcs = e.EmployeeCtcs
                    .Select(ctc => new EmployeeCtc
                    {
                        EmployeeCtcId = ctc.EmployeeCtcId,
                        CtcAmount = ctc.CtcAmount,
                        EffectiveDate = ctc.EffectiveDate,
                        EmployeeId = ctc.EmployeeId,
                        Status = ctc.Status,
                        // Map all CTC details with full payhead information
                        // PayHead information is critical for ESI logic (to identify ESI_EE and ESI_ER)
                        EmployeeCtcDetails = ctc.EmployeeCtcDetails.Select(ctcDetail => new EmployeeCtcDetail
                        {
                            EmployeeCtcDetailId = ctcDetail.EmployeeCtcDetailId,
                            Value = ctcDetail.Value,
                            Status = ctcDetail.Status,
                            // Include full PayHead information - needed to identify ESI payheads
                            PayHead = new PayHead
                            {
                                PayHeadId = ctcDetail.PayHead.PayHeadId,
                                SerialNumber = ctcDetail.PayHead.SerialNumber,
                                PayHeadName = ctcDetail.PayHead.PayHeadName, // Critical for ESI logic
                                PayHeadDisplayName = ctcDetail.PayHead.PayHeadDisplayName,
                                PayHeadFrequency = ctcDetail.PayHead.PayHeadFrequency,
                                PayHeadType = ctcDetail.PayHead.PayHeadType,
                                EligibilityMaxSalaryLimit = ctcDetail.PayHead.EligibilityMaxSalaryLimit,
                                EligibilityMinSalaryLimit = ctcDetail.PayHead.EligibilityMinSalaryLimit,
                                MinSalaryAmt = ctcDetail.PayHead.MaxSalaryAmt,
                                MaxSalaryAmt = ctcDetail.PayHead.MaxSalaryAmt,
                                PayHeadMaxAmount = ctcDetail.PayHead.PayHeadMaxAmount,
                                IsIncludeInCTC = ctcDetail.PayHead.IsIncludeInCTC,
                                IsOverrideAtCompanyLevel = ctcDetail.PayHead.IsOverrideAtCompanyLevel,
                                PayHeadMaxSalaryAmountAsPerCompany = ctcDetail.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                                IsOverrideAtEmployeeLevel = ctcDetail.PayHead.IsOverrideAtEmployeeLevel,
                                PayHeadMaxSalaryAmountEmployee = ctcDetail.PayHead.PayHeadMaxSalaryAmountEmployee,
                                Status = ctcDetail.PayHead.Status,
                                PayHeadGroup = new PayHeadGroup
                                {
                                    PayHeadGroupId = ctcDetail.PayHead.PayHeadGroup.PayHeadGroupId,
                                    PayHeadGroupName = ctcDetail.PayHead.PayHeadGroup.PayHeadGroupName,
                                    RoundedOff = ctcDetail.PayHead.PayHeadGroup.RoundedOff,
                                    EffectiveDate = ctcDetail.PayHead.PayHeadGroup.EffectiveDate,
                                }
                            }
                        }).ToList()
                    }).ToList()
                })
                .AsNoTracking() // Use AsNoTracking for read-only operations (better performance)
                .ToListAsync();

            // ====================================================================================
            // ESI CALCULATION LOGIC
            // ====================================================================================
            // Business Rule: When a new CTC is created, ESI values are set to 0.
            // However, employees should continue paying ESI until the salary creation month 
            // matches the first or second month configured in ESICalculationMonthLimit.
            // 
            // Logic:
            // 1. Return only active CTC values (Status = 1)
            // 2. If current active CTC has ESI_EE = 0 and ESI_ER = 0:
            //    - Check if there exists a previous (inactive) CTC with ESI_EE > 0 and ESI_ER > 0
            //    - If current month is NOT limit month: Map ESI values from previous inactive CTC
            //    - If current month IS limit month: Update previous CTC's ESI values to 0 in database
            // ====================================================================================
            
            // List to track CTC details that need to be updated in the database
            var ctcDetailsToUpdate = new List<EmployeeCtcDetail>();

            foreach (var employee in result)
            {
                // Only process employees that have a branch and attendance month specified
                if (employee.CompanyBranchId != Guid.Empty && !string.IsNullOrEmpty(AttendanceMonth))
                {
                    // Get ESI calculation month limit configuration for this branch
                    var esiMonthLimit = ESICalculationMonthLimitList(employee.CompanyBranchId).FirstOrDefault();
                    
                    if (esiMonthLimit != null)
                    {
                        // Check if the current salary creation month matches the first or second limit month
                        bool isLimitMonth = esiMonthLimit.FirstMonth.Equals(AttendanceMonth, StringComparison.OrdinalIgnoreCase) ||
                                           esiMonthLimit.SecondMonth.Equals(AttendanceMonth, StringComparison.OrdinalIgnoreCase);

                        // Get the active (current) CTC - Status = 1, ordered by most recent effective date
                        var activeCtc = employee.EmployeeCtcs
                            .Where(c => c.Status == 1)
                            .OrderByDescending(c => c.EffectiveDate)
                            .FirstOrDefault();

                        if (activeCtc != null && activeCtc.EmployeeCtcDetails != null)
                        {
                            // Check if active CTC has ESI_EE = 0 and ESI_ER = 0
                            var activeEsiEe = activeCtc.EmployeeCtcDetails
                                .FirstOrDefault(d => d.PayHead != null && d.PayHead.PayHeadName == "ESI_EE");
                            var activeEsiEr = activeCtc.EmployeeCtcDetails
                                .FirstOrDefault(d => d.PayHead != null && d.PayHead.PayHeadName == "ESI_ER");

                            bool activeHasZeroEsi = (activeEsiEe == null || activeEsiEe.Value == 0) &&
                                                   (activeEsiEr == null || activeEsiEr.Value == 0);

                            if (activeHasZeroEsi)
                            {
                                // Get the previous (inactive) CTC - Status = 0, ordered by most recent effective date
                                // The previous CTC should have an effective date before the active CTC's effective date
                                var previousInactiveCtc = employee.EmployeeCtcs
                                    .Where(c => c.Status == 0 && 
                                           (activeCtc.EffectiveDate == null || c.EffectiveDate < activeCtc.EffectiveDate))
                                    .OrderByDescending(c => c.EffectiveDate)
                                    .FirstOrDefault();

                                if (previousInactiveCtc != null && previousInactiveCtc.EmployeeCtcDetails != null)
                                {
                                    // Check if previous inactive CTC has ESI_EE > 0 and ESI_ER > 0
                                    var previousEsiEe = previousInactiveCtc.EmployeeCtcDetails
                                        .FirstOrDefault(d => d.PayHead != null && d.PayHead.PayHeadName == "ESI_EE");
                                    var previousEsiEr = previousInactiveCtc.EmployeeCtcDetails
                                        .FirstOrDefault(d => d.PayHead != null && d.PayHead.PayHeadName == "ESI_ER");

                                    bool previousHasNonZeroEsi = (previousEsiEe != null && previousEsiEe.Value > 0) &&
                                                                 (previousEsiEr != null && previousEsiEr.Value > 0);

                                    if (previousHasNonZeroEsi)
                                    {
                                        if (!isLimitMonth)
                                        {
                                            // Current month is NOT limit month: Map ESI values from previous inactive CTC
                                            // Remove ESI payheads from active CTC
                                            var newCtcDetails = activeCtc.EmployeeCtcDetails
                                                .Where(d => d.PayHead == null || 
                                                       (d.PayHead.PayHeadName != "ESI_EE" && d.PayHead.PayHeadName != "ESI_ER"))
                                                .ToList();

                                            // Create new ESI detail objects from previous CTC (using original IDs to maintain database reference)
                                            // These are in-memory objects for the result, but use original EmployeeCtcDetailId
                                            // so that salary details can correctly reference the actual database record
                                            var previousEsiDetails = previousInactiveCtc.EmployeeCtcDetails
                                                .Where(d => d.PayHead != null && 
                                                       (d.PayHead.PayHeadName == "ESI_EE" || d.PayHead.PayHeadName == "ESI_ER"))
                                                .Select(d => new EmployeeCtcDetail
                                                {
                                                    EmployeeCtcDetailId = d.EmployeeCtcDetailId, // Use original ID from previous CTC detail to maintain database reference
                                                    EmployeeCtcId = activeCtc.EmployeeCtcId,
                                                    PayHeadId = d.PayHeadId, // Use PayHeadId from the previous CTC detail
                                                    Value = d.Value, // Use previous CTC's ESI value
                                                    Status = d.Status,
                                                    PayHead = d.PayHead // Reference to the same PayHead object
                                                })
                                                .ToList();

                                            // Combine: active CTC details (all non-ESI payheads) + previous CTC ESI details
                                            activeCtc.EmployeeCtcDetails = newCtcDetails.Concat(previousEsiDetails).ToList();
                                        }
                                        else
                                        {
                                            // Current month IS limit month: Update previous CTC's ESI values to 0 in database
                                            if (previousEsiEe != null)
                                            {
                                                previousEsiEe.Value = 0;
                                                ctcDetailsToUpdate.Add(previousEsiEe);
                                            }
                                            if (previousEsiEr != null)
                                            {
                                                previousEsiEr.Value = 0;
                                                ctcDetailsToUpdate.Add(previousEsiEr);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // Update previous CTC's ESI values to 0 in database if limit month
            // Since we're using AsNoTracking(), we need to fetch tracked entities from the database
            if (ctcDetailsToUpdate.Any())
            {
                var detailIds = ctcDetailsToUpdate.Select(d => d.EmployeeCtcDetailId).Distinct().ToList();
                var existingDetails = await _SD_NemoDbContext.EmployeeCtcDetails
                    .Where(d => detailIds.Contains(d.EmployeeCtcDetailId))
                    .ToListAsync();
                
                foreach (var existingDetail in existingDetails)
                {
                    existingDetail.Value = 0;
                    existingDetail.ModifiedDate = DateTime.UtcNow;
                    existingDetail.ModifiedBy = "System";
                }
                await _SD_NemoDbContext.SaveChangesAsync();
            }

            // Filter to return only active CTCs (Status = 1) in the result
            foreach (var employee in result)
            {
                employee.EmployeeCtcs = employee.EmployeeCtcs
                    .Where(c => c.Status == 1)
                    .ToList();
            }

            return result;
        }

        //Salary bulk List Code 1/17/2025 ------------------------x--------------------x---------------------------x-------------------------------------x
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

        public async Task<EmployeeLoanPayment> LoanPaymentAndDueList(Guid? EmployeeID, Guid? EmployeeLoanDueId)
        {
            Log.Information("Entering LoanPaymentAndDueList in DAL to fetch data from the database.");

            var employeeLoanDue = await _SD_NemoDbContext.EmployeeLoanPayments
                .AsNoTracking()
                .Include(e => e.EmployeeLoanDues)
                .Where(x => x.EmployeeId == EmployeeID && x.EmployeeLoanDues.Any(due => due.EmployeeLoanDueId == EmployeeLoanDueId))
                .Select(x => new EmployeeLoanPayment
                {
                    EmployeeLoanPaymentId = x.EmployeeLoanPaymentId,
                    EmployeeId = x.EmployeeId,
                    Balance = x.Balance,
                    EmployeeLoanDues = x.EmployeeLoanDues
                        .Where(due => due.EmployeeLoanDueId == EmployeeLoanDueId)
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

            Log.Information("Exiting LoanPaymentAndDueList in DAL with data: {@EmployeeLoanDue}", employeeLoanDue);
            return employeeLoanDue;
        }

        public async Task UpdateLoanColumns(Guid loanPaymentId, Guid loanDueId, decimal newBalance, string remarks)
        {
            Log.Information("Updating loan columns for PaymentID: {LoanPaymentId}, DueID: {LoanDueId}", loanPaymentId, loanDueId);

            await UpdateColumnLoanPayment(loanPaymentId, newBalance);
            await UpdateColumnLoanDue(loanDueId, remarks);

            if (newBalance == 0)
            {
                var LoanStatus = "Closed";
                await UpdateColumnLoanPaymentStatus(loanPaymentId, LoanStatus);
            }
        }

        public async Task SaveSalaryBulk(
    List<Salary> salaries,
    List<SalaryDetail> salaryDetails,
    List<EmployeeLoanRecovery> employeeLoanRecoveries,
    List<SalaryLoanRecovery> salaryLoanRecoveries)
        {
            Log.Information("Saving bulk salary data for {SalaryCount} salaries, {DetailCount} details, {LoanRecCount} loan recoveries, {SalaryLoanRecCount} salary loan recoveries",
                salaries.Count, salaryDetails.Count, employeeLoanRecoveries.Count, salaryLoanRecoveries.Count);

            var bulkConfig = new BulkConfig { PreserveInsertOrder = true, SetOutputIdentity = true };
            var now = DateTime.UtcNow;

            foreach (var salary in salaries)
            {
                salary.CreatedBy = "System";
                salary.CreatedDate = now;
                salary.ModifiedBy = "System";
                salary.ModifiedDate = now;
                // Set other defaults if needed
            }

            foreach (var detail in salaryDetails)
            {
                detail.CreatedBy = "System";
                detail.CreatedDate = now;
                detail.ModifiedBy = "System";
                detail.ModifiedDate = now;
            }

            foreach (var loanRecovery in employeeLoanRecoveries)
            {
                loanRecovery.CreatedBy = "System";
                loanRecovery.CreatedDate = now;
                loanRecovery.ModifiedBy = "System";
                loanRecovery.ModifiedDate = now;
            }

            foreach (var salaryLoanRecovery in salaryLoanRecoveries)
            {
                salaryLoanRecovery.CreatedBy = "System";
                salaryLoanRecovery.CreatedDate = now;
                salaryLoanRecovery.ModifiedBy = "System";
                salaryLoanRecovery.ModifiedDate = now;
            }

            await _SD_NemoDbContext.BulkInsertAsync(salaries, bulkConfig);
            await _SD_NemoDbContext.BulkInsertAsync(salaryDetails, bulkConfig);
            await _SD_NemoDbContext.BulkInsertAsync(employeeLoanRecoveries, bulkConfig);
            await _SD_NemoDbContext.BulkInsertAsync(salaryLoanRecoveries, bulkConfig);
        }

        public async Task<EmployeeLoanPayment> LoanPaymentAndDueListforDelete(Guid EmployeeLoanDueId, Guid? EmployeeID, string Month, string Year)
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

            // Query with proper filtering and AsNoTracking for fresh data
            var employeeLoanDue = await _SD_NemoDbContext.EmployeeLoanPayments
                .AsNoTracking() // Ensure fresh data is fetched every time
                .Where(x => x.EmployeeId == EmployeeID &&
                            x.EmployeeLoanDues.Any(d => d.EmployeeLoanDueId == EmployeeLoanDueId &&
                                                        d.DueDate.HasValue &&
                                                        d.DueDate.Value.Month == parsedMonth &&
                                                        d.DueDate.Value.Year == parsedYear))
                .Select(x => new EmployeeLoanPayment
                {
                    EmployeeLoanPaymentId = x.EmployeeLoanPaymentId,
                    EmployeeId = x.EmployeeId,
                    Balance = x.Balance,
                    EmployeeBasicDetail = x.EmployeeBasicDetail,
                    Loan = x.Loan,
                    EmployeeLoanDues = x.EmployeeLoanDues
                        .Where(d => d.EmployeeLoanDueId == EmployeeLoanDueId &&
                                    d.DueDate.HasValue &&
                                    d.DueDate.Value.Month == parsedMonth &&
                                    d.DueDate.Value.Year == parsedYear)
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

            Log.Information("Exiting LoanPaymentAndDueList in DAL with data: {@EmployeeLoanDue}", employeeLoanDue);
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

        public async Task<bool> UpdateModeLoanDue(Guid id, string? newValue)
        {
            var entity = await _SD_NemoDbContext.EmployeeLoanDues.FirstOrDefaultAsync(e => e.EmployeeLoanDueId == id);
            if (entity == null)
            {
                return false; // Entity not found
            }

            // Update the specific column
            entity.ModeOfPayment = newValue;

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

        public async Task<bool> UpdateColumnLoanPaymentStatus(Guid id, string? newValue)
        {
            var entity = await _SD_NemoDbContext.EmployeeLoanPayments.FirstOrDefaultAsync(e => e.EmployeeLoanPaymentId == id);
            if (entity == null)
            {
                return false; // Entity not found
            }

            // Update the specific column
            entity.LoanStatus = newValue;

            // Save changes
            _SD_NemoDbContext.Entry(entity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<Guid> GetPayHeadIdByNameAsync(string payHeadName)
        {
            return await _SD_NemoDbContext.PayHeads
                .Where(p => p.PayHeadName == payHeadName && p.Status == 1)
                .Select(p => p.PayHeadId)
                .FirstOrDefaultAsync();
        }

        public async Task<EmployeeTDSHeader> GetActiveTDSHeaderAsync(
    Guid employeeId,
    Guid utilityFinancialYearId)
        {
            return await _SD_NemoDbContext.EmployeeTDSHeaders
                .FirstOrDefaultAsync(x =>
                    x.EmployeeID == employeeId &&
                    x.UtilityFinancialYearId == utilityFinancialYearId &&
                    x.Status == 1);
        }

        public async Task<EmployeeTDSSchedule> GetTDSScheduleByMonthAsync(
    Guid employeeTDSHeaderId,
    DateTime monthAndYear)
        {
            return await _SD_NemoDbContext.EmployeeTDSSchedules
                .FirstOrDefaultAsync(x =>
                    x.EmployeeTDSHeaderID == employeeTDSHeaderId &&
                    x.MonthAndYear == monthAndYear);
        }

        public async Task UpdateTDSScheduleAsync(EmployeeTDSSchedule schedule)
        {
            _SD_NemoDbContext.EmployeeTDSSchedules.Update(schedule);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task UpdateTDSHeaderAsync(EmployeeTDSHeader header)
        {
            _SD_NemoDbContext.EmployeeTDSHeaders.Update(header);
            await _SD_NemoDbContext.SaveChangesAsync();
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
        public async Task<List<Salary>> PaymentAdviceReport(Guid employeeId, string month, string salaryYear)
        {
            var salaries = await _SD_NemoDbContext.Salaries
                .Include(s => s.EmployeeBasicDetail)
                .Include(s => s.CompanyBranch)
                    .ThenInclude(cb => cb.Currency)
                .Include(s => s.EmployeeBankDetail)
                .Include(s => s.SalaryLoanRecoveries)
                    .ThenInclude(lr => lr.EmployeeLoanRecovery)
                        .ThenInclude(elr => elr.EmployeeLoanDue)
                            .ThenInclude(eld => eld.EmployeeLoanPayment)
                .Where(s => s.EmployeeId == employeeId && s.Month == month && s.SalaryYear == salaryYear)
                .ToListAsync();
            return salaries;
        }
        public async Task<List<Salary>> PaymentAdviceReport(string type, string month, string salaryYear)
        {
            // Convert the month string to its numeric value
            var monthNames = new[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            int parsedMonth = Array.IndexOf(monthNames, month) + 1;
            if (parsedMonth == 0)
            {
                throw new ArgumentException("Invalid month name provided.");
            }

            // Parse the year to an integer
            if (!int.TryParse(salaryYear, out int parsedYear))
            {
                throw new ArgumentException("Invalid year provided.");
            }

            // Query Salaries and include necessary relationships
            var salaries = await _SD_NemoDbContext.Salaries
                .AsNoTracking()
                .Include(s => s.EmployeeBasicDetail)
                .Include(s => s.CompanyBranch)
                    .ThenInclude(cb => cb.Currency)
                .Include(s => s.EmployeeBankDetail)
                .Include(s => s.SalaryLoanRecoveries)
                .Where(s => s.Month == month && s.SalaryYear == salaryYear)
                .ToListAsync();

            return salaries;
        }
        public async Task<List<EmployeeLoanPayment>> GetLoanPaymentsAsync(List<Guid?> employeeIds, int month, int year)
        {
            return await _SD_NemoDbContext.EmployeeLoanPayments
                .Where(e => employeeIds.Contains(e.EmployeeId) &&
                            e.DateofPayment.HasValue &&
                            e.DateofPayment.Value.Month == month &&
                            e.DateofPayment.Value.Year == year)
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task<EmployeeBasicDetail> GetEmployeeCtcAndAttendance(Guid employeeId, string month, string year)
        {
            var employee = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(e => e.EmployeeCtcs)
                    .ThenInclude(c => c.EmployeeCtcDetails)
                        .ThenInclude(d => d.PayHead)
                            .ThenInclude(p => p.PayHeadGroup)
                .Include(e => e.EmployeeAttendances)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (employee == null)
                return null;

            // Filter CTC by status = 1 (only active CTCs)
            employee.EmployeeCtcs = employee.EmployeeCtcs
                .Where(c => c.Status == 1)
                .ToList();

            // Filter Attendance based on Month/Year
            employee.EmployeeAttendances = employee.EmployeeAttendances
                .Where(a => a.AttendanceMonth == month && a.AttendanceYear == year)
                .ToList();

            return employee;
        }


        public async Task<bool> UpdateEmployeeCtcAndAttendance(EmployeeCtcAttendanceUpdate dto)
        {
            try
            {
                // Update Attendance
                if (dto.EmployeeAttendances != null && dto.EmployeeAttendances.Any())
                {
                    foreach (var att in dto.EmployeeAttendances)
                    {
                        var existingAttendance = await _SD_NemoDbContext.EmployeeAttendances
                            .FirstOrDefaultAsync(a => a.EmployeeAttendanceId == att.EmployeeAttendanceId);

                        if (existingAttendance != null)
                        {
                            existingAttendance.PresentDays = att.PresentDays;
                            existingAttendance.AbsentDays = att.AbsentDays;
                            existingAttendance.TotalDaysPayable = att.TotalDaysPayable;
                            _SD_NemoDbContext.Entry(existingAttendance).State = EntityState.Modified;
                        }
                    }
                }

                // Update CTC Details
                if (dto.EmployeeCtcDetails != null && dto.EmployeeCtcDetails.Any())
                {
                    foreach (var ctcDetail in dto.EmployeeCtcDetails)
                    {
                        var existingDetail = await _SD_NemoDbContext.EmployeeCtcDetails
                            .FirstOrDefaultAsync(c => c.EmployeeCtcDetailId == ctcDetail.EmployeeCtcDetailId);

                        if (existingDetail != null)
                        {
                            existingDetail.Value = ctcDetail.Value;
                            _SD_NemoDbContext.Entry(existingDetail).State = EntityState.Modified;
                        }
                    }
                }

                await _SD_NemoDbContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<MonthYearDTO>> GetDistinctMonths()
        {
            var distinctMonthYear = await _SD_NemoDbContext.Salaries
                .AsNoTracking()
                .Where(s => !string.IsNullOrEmpty(s.Month))
                .GroupBy(s => new { s.Month, s.SalaryYear })
                .Select(g => new MonthYearDTO
                {
                    Month = g.Key.Month,
                    SalaryYear = g.Key.SalaryYear ?? string.Empty
                })
                .OrderBy(m => m.SalaryYear)
                .ThenBy(m => m.Month)
                .ToListAsync();

            return distinctMonthYear;
        }

        public async Task<List<EmployeeBasicDetail>> GetEmployeesByMonth(string month)
        {
            var distinctEmployeeIds = await _SD_NemoDbContext.Salaries
                .AsNoTracking()
                .Where(s => s.Month == month && s.EmployeeId.HasValue)
                .Select(s => s.EmployeeId.Value)
                .Distinct()
                .ToListAsync();

            var employees = await _SD_NemoDbContext.EmployeeBasicDetails
                .AsNoTracking()
                .Where(e => distinctEmployeeIds.Contains(e.EmployeeId))
                .Select(e => new EmployeeBasicDetail
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeCode = e.EmployeeCode
                })
                .ToListAsync();

            return employees;
        }

        public async Task<SalarySummary> GetSalarySummaryByMonth(string month, string year)
        {
            return await _SD_NemoDbContext.SalarySummaries
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Month == month && s.SalaryYear == year);
        }

        public async Task<SalarySummary> UpdateOrCreateSalarySummary(string month, string year)
        {
            Log.Information("Updating salary summary for Month: {Month}, Year: {Year}", month, year);

            // Get aggregated data from salaries for the given month and year
            // TotalFixedSalaryAmount = Sum of MonthlySalaryAmount (the fixed monthly salary amount shown on screen)
            var salaryData = await _SD_NemoDbContext.Salaries
                .Where(s => s.Month == month && s.SalaryYear == year)
                .GroupBy(s => 1)
                .Select(g => new
                {
                    TotalFixedSalaryAmount = g.Sum(s => s.MonthlySalaryAmount ?? 0),
                    TotalGrossSalary = g.Sum(s => s.MonthlySalaryAmount ?? 0),
                    TotalDeductions = g.Sum(s => s.MonthlySalaryDeduction ?? 0),
                    TotalNetSalary = g.Sum(s => s.MonthlySalaryNetAmount ?? 0),
                    TotalEarnedSalaryAmount = g.Sum(s => s.MonthlySalaryAmount ?? 0),
                    TotalEmployeesProcessed = g.Where(s => s.EmployeeId.HasValue).Select(s => s.EmployeeId.Value).Distinct().Count(),
                    PayRunDate = g.Max(s => s.CreatedDate)
                })
                .FirstOrDefaultAsync();

            if (salaryData == null)
            {
                Log.Warning("No salary data found for Month: {Month}, Year: {Year}", month, year);
                return null;
            }

            // Check if summary already exists
            var existingSummary = await _SD_NemoDbContext.SalarySummaries
                .FirstOrDefaultAsync(s => s.Month == month && s.SalaryYear == year);

            if (existingSummary != null)
            {
                // Update existing summary
                existingSummary.TotalFixedSalaryAmount = salaryData.TotalFixedSalaryAmount;
                existingSummary.TotalGrossSalary = salaryData.TotalGrossSalary;
                existingSummary.TotalDeductions = salaryData.TotalDeductions;
                existingSummary.TotalNetSalary = salaryData.TotalNetSalary;
                existingSummary.TotalEarnedSalaryAmount = salaryData.TotalEarnedSalaryAmount;
                existingSummary.TotalEmployeesProcessed = salaryData.TotalEmployeesProcessed;
                existingSummary.PayRunDate = salaryData.PayRunDate;
                existingSummary.ModifiedDate = DateTime.UtcNow;
                existingSummary.ModifiedBy = "System";

                _SD_NemoDbContext.Entry(existingSummary).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();

                Log.Information("Updated existing salary summary for Month: {Month}, Year: {Year}", month, year);
                return existingSummary;
            }
            else
            {
                // Create new summary
                var newSummary = new SalarySummary
                {
                    SalarySummaryId = Guid.NewGuid(),
                    Month = month,
                    SalaryYear = year,
                    TotalFixedSalaryAmount = salaryData.TotalFixedSalaryAmount,
                    TotalGrossSalary = salaryData.TotalGrossSalary,
                    TotalDeductions = salaryData.TotalDeductions,
                    TotalNetSalary = salaryData.TotalNetSalary,
                    TotalEarnedSalaryAmount = salaryData.TotalEarnedSalaryAmount,
                    TotalEmployeesProcessed = salaryData.TotalEmployeesProcessed,
                    PayRunDate = salaryData.PayRunDate,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = "System",
                    ModifiedBy = "System"
                };

                await _SD_NemoDbContext.SalarySummaries.AddAsync(newSummary);
                await _SD_NemoDbContext.SaveChangesAsync();

                Log.Information("Created new salary summary for Month: {Month}, Year: {Year}", month, year);
                return newSummary;
            }
        }





    }
}
