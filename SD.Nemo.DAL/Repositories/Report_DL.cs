using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SD.Nemo.DAL.Repositories.Report_DL;

namespace SD.Nemo.DAL.Repositories
{
    public class Report_DL : IReport_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Report_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public List<Department> DepartmentReportList()
        {
            var result = _SD_NemoDbContext;
            return result.Departments.ToList();
        }

        public List<Designation> DesignationReportList()
        {
            var result = _SD_NemoDbContext;
            return result.Designations.ToList();
        }


        public List<EmployeeBasicDetail> EmployeeReportList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeBasicDetails.ToList();
        }





        //public List<EmployeeBasicDetail> TableReportList()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeBasicDetails
        //        .Include(bd => bd.EmployeeBankDetails)
        //        .Include(C => C.EmployeeContactDetails)
        //        .Include(E => E.EmployeeEducationDetails)
        //        .Include(I => I.EmployeeIdentificationProofs)
        //          .Include(F => F.EmployeeFamilyDetails).ToList();
        //}     


        public List<string> TableReportList()
        {
            var tableNames = _SD_NemoDbContext.Model.GetEntityTypes()
                .Select(t => t.GetTableName())
                .ToList();
            return tableNames;
        }




        public async Task<Dictionary<string, List<string>>> GetAllTableColumnsAsync()
        {
            var columnData = new Dictionary<string, List<string>>();
            var tables = _SD_NemoDbContext.Model.GetEntityTypes()
                             .Select(t => t.GetTableName())
                             .Distinct()
                             .ToList();

            using (var connection = _SD_NemoDbContext.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                foreach (var table in tables)
                {
                    var command = connection.CreateCommand();
                    command.CommandText = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{table}'";

                    var columns = new List<string>();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            columns.Add(reader.GetString(0));
                        }
                    }

                    columnData.Add(table, columns);
                }
            }

            return columnData;
        }



        public async Task<Dictionary<string, List<string>>> GetParticularTableColumns(List<string> tableNames)
        {
            var columnData = new Dictionary<string, List<string>>();

            using (var connection = _SD_NemoDbContext.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                foreach (var table in tableNames)
                {
                    var command = connection.CreateCommand();
                    command.CommandText = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{table}'";

                    var columns = new List<string>();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            columns.Add(reader.GetString(0));
                        }
                    }

                    columnData.Add(table, columns);
                }
            }

            return columnData;
        }





        public async Task<IEnumerable<EmployeeReport>> EmployeeAllDataReport(List<Guid> employeeIds, List<Guid> departmentIds, List<Guid> designationIds)
        {
            return await _SD_NemoDbContext.EmployeeReports
                .Where(e => employeeIds.Contains(e.EmployeeId)
                            && departmentIds.Contains(e.DepartmentId)
                            && designationIds.Contains(e.DesignationId))
                .ToListAsync();
        }


        //public List<Salary> SalaryReportList()
        //{
        //    return _SD_NemoDbContext.Salaries
        //        .AsNoTracking()
        //         .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(Ds => Ds.Designation)
        //          .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Department)
        //         .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(C => C.Company)
        //         .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(B => B.CompanyBranch)
        //         .Include(B => B.EmployeeBankDetail)
        //         .Include(A => A.EmployeeAttendance)
        //         //  .Include(C => C.CompanyBranch)
        //         .Include(Sd => Sd.SalaryDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
        //         .Include(Sd => Sd.SalaryDetails).ThenInclude(Ec => Ec.EmployeeCtcDetail)
        //        .Include(Sl => Sl.SalaryLoanRecoveries)
        //        .ThenInclude(El => El.EmployeeLoanRecovery)
        //        .ThenInclude(D => D.EmployeeLoanDue).ThenInclude(P => P.EmployeeLoanPayment).ThenInclude(L => L.Loan).ThenInclude(P => P.PayHead)


        //        .ToList();
        //}



        public async Task<List<Salary>> SalaryReportList(Guid branchId, string? month = null, string? salaryYear = null, Guid? departmentId = null, Guid? designationId = null)
        {
            return await _SD_NemoDbContext.Salaries
                .AsNoTracking()
                .Where(s =>
                    s.EmployeeBasicDetail.CompanyBranch.Id == branchId &&
                    (string.IsNullOrEmpty(month) || s.Month == month) &&
                    (string.IsNullOrEmpty(salaryYear) || s.SalaryYear == salaryYear) &&
                    (!departmentId.HasValue || s.EmployeeBasicDetail.Department.DepartmentId == departmentId) &&
                    (!designationId.HasValue || s.EmployeeBasicDetail.Designation.Id == designationId))
                .OrderBy(s => s.EmployeeBasicDetail.EmployeeFirstName)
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

                        // Replaced LeaveTypeMasters with EmployeeleaveDetails including LeaveTypeName
                        EmployeeleaveDetails = s.EmployeeBasicDetail.EmployeeleaveDetails
                            .Select(el => new EmployeeleaveDetail
                            {
                                EmployeeleaveDetailID = el.EmployeeleaveDetailID,
                                LeaveTypeMaster = new LeaveTypeMaster
                                {
                                    LeaveTypeName = el.LeaveTypeMaster.LeaveTypeName
                                },
                                Availed = el.Availed
                            }).ToList(),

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
                        Company = new Company
                        {
                            CompanyId = s.EmployeeBasicDetail.Company.CompanyId,
                            CompanyName = s.EmployeeBasicDetail.Company.CompanyName
                        },

                        CompanyBranch = new CompanyBranch
                        {
                            Id = s.EmployeeBasicDetail.CompanyBranch.Id,
                            CompanyBranchName = s.EmployeeBasicDetail.CompanyBranch.CompanyBranchName,

                            CompanyStatutoryIdentities = s.EmployeeBasicDetail.CompanyBranch.CompanyStatutoryIdentities
                                .Select(csi => new CompanyStatutoryIdentity
                                {
                                    Id = csi.Id,
                                    CompanyPfNo = string.IsNullOrEmpty(csi.CompanyPfNo) ? "NA" : csi.CompanyPfNo,
                                    CompanyEsiNo = string.IsNullOrEmpty(csi.CompanyEsiNo) ? "NA" : csi.CompanyEsiNo,
                                }).ToList(),
                            Currency = new Currency
                            {
                                CurrencyName = s.EmployeeBasicDetail.CompanyBranch.Currency.CurrencyName,
                                CurrencySymbol = s.EmployeeBasicDetail.CompanyBranch.Currency.CurrencySymbol
                            },

                            BranchAddressDetails = s.EmployeeBasicDetail.CompanyBranch.BranchAddressDetails
                                .Select(bad => new BranchAddressDetail
                                {
                                    Id = bad.Id,
                                    AddressLine = bad.AddressLine,
                                    PinCode = bad.PinCode,
                                    Status = bad.Status,

                                    Country = bad.Country == null ? null : new Location
                                    {
                                        Id = bad.Country.Id,
                                        LocationName = bad.Country.LocationName
                                    },

                                    State = bad.State == null ? null : new Location
                                    {
                                        Id = bad.State.Id,
                                        LocationName = bad.State.LocationName
                                    },

                                    City = bad.City == null ? null : new Location
                                    {
                                        Id = bad.City.Id,
                                        LocationName = bad.City.LocationName
                                    }
                                }).ToList(),
                        },

                        EmployeeStatutoryIdentityNo = s.EmployeeBasicDetail.EmployeeStatutoryIdentityNo
                            .Select(si => new EmployeeStatutoryIdentityNo
                            {
                                Id = si.Id,
                                EmployeePfno = si.EmployeePfno,
                                EmployeeEsino = si.EmployeeEsino
                            }).ToList(),

                        EmployeeFamilyDetails = s.EmployeeBasicDetail.EmployeeFamilyDetails
                            .Select(f => new EmployeeFamilyDetail
                            {
                                EmployeeFamilyId = f.EmployeeFamilyId,
                                MemberName = f.MemberName,
                                MemberRelation = f.MemberRelation
                            }).ToList(),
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

                    SalaryDetails = s.SalaryDetails.Select(sd => new SalaryDetail
                    {
                        SalaryDetailId = sd.SalaryDetailId,
                        PayHeadId = sd.PayHeadId,
                        Amount = sd.Amount,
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
                            IsOverrideAtCompanyLevel = sd.PayHead.IsOverrideAtCompanyLevel,
                            IncludeInSalarySlip = sd.PayHead.IncludeInSalarySlip,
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
                                EffectiveDate = sd.PayHead.PayHeadGroup.EffectiveDate
                            }
                        },
                        EmployeeCtcDetail = new EmployeeCtcDetail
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

                                        PayHead = new PayHead
                                        {
                                            PayHeadId = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.PayHead.PayHeadId,
                                            PayHeadName = lr.EmployeeLoanRecovery.EmployeeLoanDue.EmployeeLoanPayment.Loan.PayHead.PayHeadName
                                        }
                                    }
                                }
                            }
                        }
                    }).ToList()
                })
                .ToListAsync();
        }



        //public async Task<List<SalarybranchDto>> GetSalaryDetail()
        //{
        //    var result = await _SD_NemoDbContext.Salaries
        //    .GroupBy(s => new
        //    {
        //        s.BranchId,
        //        s.CompanyBranch.CompanyBranchName,

        //    })
        //    .Select(g => new SalarybranchDto
        //    {
        //        BranchId = g.Key.BranchId,
        //        BranchName = g.Key.CompanyBranchName,

        //        Salaries = g.Select(s => new Branchdto
        //        {
        //            Month = s.Month,
        //            SalaryYear = s.SalaryYear
        //        }).ToList()
        //    })
        //    .ToListAsync();
        //    return result;
        //}



        //public List<EmployeeContactDetail> EmployeeContactdetailReport()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeContactDetails
        //        .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Department)
        //        .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Designation)
        //        .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.CompanyBranch)
        //           .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.Company)


        //        .ToList();
        //}


        //public List<EmployeeContactDetail> EmployeeContactdetailReport(Guid ? companyId = null, Guid? branchId = null,Guid? departmentId = null,Guid? designationId = null, int? status = null)
        //{
        //    var query = _SD_NemoDbContext.EmployeeContactDetails
        //       .AsNoTracking()
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Department)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Designation)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(b => b.CompanyBranch)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(b => b.Company)
        //        .AsQueryable();


        //    if (companyId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.CompanyId == companyId.Value);

        //    if (branchId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.CompanyBranchId == branchId.Value);

        //    if (departmentId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.DepartmentId == departmentId.Value);

        //    if (designationId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.DesignationId == designationId.Value);

        //    if (status.HasValue)
        //        query = query.Where(e => e.Status == status.Value);

        //    return query.ToList();
        //}


        public IQueryable<EmployeeContactDetail> EmployeeContactdetailReport(
Guid? companyId = null,
Guid? branchId = null,
Guid? departmentId = null,
Guid? designationId = null,
int? status = null, string? orderBy = null,
    string? groupBy = null)
        {
            var query = _SD_NemoDbContext.EmployeeContactDetails
                .AsNoTracking()
                .Include(e => e.EmployeeBasicDetail)
            .ThenInclude(d => d.Department)
        .Include(e => e.EmployeeBasicDetail)
            .ThenInclude(d => d.Designation)
                .Where(e => !companyId.HasValue || e.EmployeeBasicDetail.CompanyId == companyId.Value)
                .Where(e => !branchId.HasValue || e.EmployeeBasicDetail.CompanyBranchId == branchId.Value)
                .Where(e => !departmentId.HasValue || e.EmployeeBasicDetail.DepartmentId == departmentId.Value)
                .Where(e => !designationId.HasValue || e.EmployeeBasicDetail.DesignationId == designationId.Value)
                .Where(e => !status.HasValue || e.EmployeeBasicDetail.Status == status.Value);
            if (!string.IsNullOrEmpty(orderBy))
            {
                switch (orderBy.ToLower())
                {
                    case "department":
                        query = query.OrderBy(e => e.EmployeeBasicDetail.Department.DepartmentName);
                        break;

                    case "designation":
                        query = query.OrderBy(e => e.EmployeeBasicDetail.Designation.DesignationName);
                        break;

                    case "employeename":
                        query = query
                            .OrderBy(e => e.EmployeeBasicDetail.EmployeeFirstName)
                            .ThenBy(e => e.EmployeeBasicDetail.EmployeeLastName);
                        break;
                }
            }

            return query;
        }

        //public List<EmployeeEducationDetail> EmployeeEducationDetailReport()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeEducationDetails
        //          .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Department)
        //        .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Designation)
        //        .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.CompanyBranch)
        //           .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.Company)

        //        .ToList();
        //}


        //public List<EmployeeEducationDetail> EmployeeEducationDetailReport( Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null)
        //{
        //    var query = _SD_NemoDbContext.EmployeeEducationDetails
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Department)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Designation)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(b => b.CompanyBranch)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(b => b.Company)
        //        .AsQueryable();


        //    if (companyId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.CompanyId == companyId.Value);

        //    if (branchId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.CompanyBranchId == branchId.Value);

        //    if (departmentId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.DepartmentId == departmentId.Value);

        //    if (designationId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.DesignationId == designationId.Value);

        //    if (status.HasValue)
        //        query = query.Where(e => e.Status == status.Value);

        //    return query.ToList();
        //}



        public IQueryable<EmployeeEducationDetail> EmployeeEducationDetailReport(
  Guid? companyId = null,
  Guid? branchId = null,
  Guid? departmentId = null,
  Guid? designationId = null,
  int? status = null)
        {
            var query = _SD_NemoDbContext.EmployeeEducationDetails
                .AsNoTracking()
                .Where(e => !companyId.HasValue || e.EmployeeBasicDetail.CompanyId == companyId.Value)
                .Where(e => !branchId.HasValue || e.EmployeeBasicDetail.CompanyBranchId == branchId.Value)
                .Where(e => !departmentId.HasValue || e.EmployeeBasicDetail.DepartmentId == departmentId.Value)
                .Where(e => !designationId.HasValue || e.EmployeeBasicDetail.DesignationId == designationId.Value)
                .Where(e => !status.HasValue || e.EmployeeBasicDetail.Status == status.Value);

            return query;
        }


        //public List<EmployeeNominee> EmployeeNomnieDetailReport()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeNominees
        //        .Include(Nt => Nt.EmployeeNomineeType)
        //        .Include(F => F.EmployeeFamilyDetail).ThenInclude(Fd => Fd.EmployeeContactDetailsFamilies)
        //          .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Department)
        //        .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Designation)
        //        .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.CompanyBranch)
        //           .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.Company)

        //        .ToList();
        //}


        //public List<EmployeeNominee> EmployeeNomnieDetailReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null)
        //{
        //    var query = _SD_NemoDbContext.EmployeeNominees
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Department)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Designation)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(b => b.CompanyBranch)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(b => b.Company)
        //        .AsQueryable();


        //    if (companyId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.CompanyId == companyId.Value);

        //    if (branchId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.CompanyBranchId == branchId.Value);

        //    if (departmentId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.DepartmentId == departmentId.Value);

        //    if (designationId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.DesignationId == designationId.Value);

        //    if (status.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.Status == status.Value);

        //    return query.ToList();
        //}

        public IQueryable<EmployeeNominee> EmployeeNomineeDetailReport(
   Guid? companyId = null,
   Guid? branchId = null,
   Guid? departmentId = null,
   Guid? designationId = null,
   int? status = null)
        {
            var query = _SD_NemoDbContext.EmployeeNominees
                .AsNoTracking()
                .Where(e => !companyId.HasValue || e.EmployeeBasicDetail.CompanyId == companyId.Value)
                .Where(e => !branchId.HasValue || e.EmployeeBasicDetail.CompanyBranchId == branchId.Value)
                .Where(e => !departmentId.HasValue || e.EmployeeBasicDetail.DepartmentId == departmentId.Value)
                .Where(e => !designationId.HasValue || e.EmployeeBasicDetail.DesignationId == designationId.Value)
                .Where(e => !status.HasValue || e.EmployeeBasicDetail.Status == status.Value);

            return query;
        }

        //public List<EmployeeFamilyDetail> EmployeeFamilyDetailReport()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeFamilyDetails
        //        .AsNoTracking()
        //          .Include(Fd => Fd.EmployeeContactDetailsFamilies)
        //          .Include(F => F.EmployeeBasicDetail).ThenInclude(D => D.Department)
        //          .Include(F => F.EmployeeBasicDetail).ThenInclude(D => D.Designation)
        //          .Include(F => F.EmployeeBasicDetail).ThenInclude(D => D.CompanyBranch)


        //        .ToList();
        //}



        //public List<EmployeeFamilyDetail> EmployeeFamilyDetailReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null)
        //{
        //    var query = _SD_NemoDbContext.EmployeeFamilyDetails
        //        .AsNoTracking()
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Department)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Designation)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(b => b.CompanyBranch)
        //        .Include(e => e.EmployeeBasicDetail).ThenInclude(b => b.Company)
        //        .AsQueryable();


        //    if (companyId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.CompanyId == companyId.Value);

        //    if (branchId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.CompanyBranchId == branchId.Value);

        //    if (departmentId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.DepartmentId == departmentId.Value);

        //    if (designationId.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.DesignationId == designationId.Value);

        //    if (status.HasValue)
        //        query = query.Where(e => e.EmployeeBasicDetail.Status == status.Value);

        //    return query.ToList();
        //}


        public IQueryable<EmployeeFamilyDetail> EmployeeFamilyDetailReport(
     Guid? companyId = null,
     Guid? branchId = null,
     Guid? departmentId = null,
     Guid? designationId = null,
     int? status = null)
        {
            var query = _SD_NemoDbContext.EmployeeFamilyDetails
                .AsNoTracking()
                .Where(e => !companyId.HasValue || e.EmployeeBasicDetail.CompanyId == companyId.Value)
                .Where(e => !branchId.HasValue || e.EmployeeBasicDetail.CompanyBranchId == branchId.Value)
                .Where(e => !departmentId.HasValue || e.EmployeeBasicDetail.DepartmentId == departmentId.Value)
                .Where(e => !designationId.HasValue || e.EmployeeBasicDetail.DesignationId == designationId.Value)
                .Where(e => !status.HasValue || e.EmployeeBasicDetail.Status == status.Value);

            return query;
        }



        public async Task<List<Salary>> EpfReport(string? EstablishmentID, string AttendanceMonth)
        {
            return await _SD_NemoDbContext.Salaries
                .Where(x => x.Month == AttendanceMonth)
                .Include(E => E.EmployeeBasicDetail)
                   .ThenInclude(ctc => ctc.EmployeeCtcs)
                    .ThenInclude(ctcD => ctcD.EmployeeCtcDetails)
                    .ThenInclude(p => p.PayHead)
                    .ThenInclude(g => g.PayHeadGroup)
                .Include(bd => bd.EmployeeBankDetail)
                .Include(Cb => Cb.CompanyBranch).ThenInclude(Cb => Cb.CompanyStatutoryIdentities.Where(x => x.CompanyPfNo == EstablishmentID))
                .Include(Sd => Sd.SalaryDetails)
                    .AsNoTracking()
                .ToListAsync();
        }



        public async Task<List<EmployeeBasicDetail>> GetForm11ReportsDetailsAsync(Guid branchId, string month)
        {
            var form11EmployeeBasicDetails = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(e => e.EmployeeFamilyDetails)
                .Include(e => e.EmployeePersonalDetails)
                .Include(e => e.EmployeeContactDetails)
                .Include(e => e.EmployeeStatutoryIdentityNo)
                .Include(e => e.EmployeeBankDetails)
                .Include(e => e.CompanyBranch)
                .Include(e => e.Salaries)
                .Include(e => e.EmployeeEducationDetails)
                .Include(e => e.PfPreviousEmployeeDetails)
                .Where(e => e.CompanyBranchId == branchId &&
                            e.Salaries.Any(s => s.Month == month))
                .ToListAsync();

            return form11EmployeeBasicDetails;
        }



        public async Task<EmployeeBasicDetail> GetForm3AReportsdetailasync(Guid EmployeeId)
        {
            var form3Aemployeebasicdetail = await _SD_NemoDbContext.EmployeeBasicDetails
              .Include(e => e.EmployeeFamilyDetails)
            .Include(e => e.EmployeePersonalDetails)
            .Include(e => e.EmployeeStatutoryIdentityNo)
            .Include(e => e.EmployeeBankDetails)
            .Include(e => e.EmployeeCtcs)
            .Include(e => e.CompanyBranch)
            .Include(e => e.Salaries)
            .ThenInclude(s => s.SalaryDetails)
            .ThenInclude(sd => sd.PayHead)
            .ThenInclude(ph => ph.PayHeadDetails)
            .FirstOrDefaultAsync(e => e.EmployeeId == EmployeeId);
            return form3Aemployeebasicdetail;
        }


        public List<ReimbursementRequest> ReimbursementRequestListByType(Guid type, DateTime startDate, DateTime endDate)
        {
            var result = _SD_NemoDbContext;
            return result.ReimbursementRequests.Where(T => T.ReimburshmentMasterId == type && T.DateOfRequest >= startDate
                        && T.DateOfRequest <= endDate)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(e => e.Department)
                 .Include(E => E.EmployeeBasicDetail).ThenInclude(e => e.Designation)
                .Include(L => L.ReimburshmentLimits)
                .ToList();
        }



        public List<ReimbursementRequest> ReimbursementRequestListByType(string type, DateTime startDate, DateTime endDate)
        {
            var query = _SD_NemoDbContext.ReimbursementRequests
                .Include(E => E.EmployeeBasicDetail).ThenInclude(e => e.Department)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(e => e.Designation)
                .Include(L => L.ReimburshmentLimits)
                .Where(T => T.DateOfRequest >= startDate && T.DateOfRequest <= endDate);

            if (!string.Equals(type, "All", StringComparison.OrdinalIgnoreCase))
            {
                Guid typeGuid = Guid.Parse(type);
                query = query.Where(T => T.ReimburshmentMasterId == typeGuid);
            }

            return query.ToList();
        }



        //public async Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync()
        //{
        //    var data = await (from e in _SD_NemoDbContext.EmployeeExtensionReport
        //                      select new EmployeeExtensionReport
        //                      {
        //                          EmployeeId = e.EmployeeId,
        //                          EmployeeName = e.EmployeeName,
        //                          EmployeeCode = e.EmployeeCode,
        //                          CompanyBranchName = e.CompanyBranchName,
        //                          DepartmentName = e.DepartmentName,
        //                          DesignationName = e.DesignationName,
        //                          FloorNumber = e.FloorNumber,
        //                          SeatingType = e.SeatingType,
        //                          GroupLeader = e.GroupLeader,
        //                          ExtensionNo = e.ExtensionNo,
        //                          WorkPhoneNo = e.WorkPhoneNo,
        //                          PrimaryMobileNo = e.PrimaryMobileNo,
        //                          EmergencyContactNumber = e.EmergencyContactNumber,
        //                          EmployeeBloodGroup = e.EmployeeBloodGroup,
        //                          Email = e.Email,

        //                      }).ToListAsync();

        //    return data;
        //}



        public async Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null)
        {
            var query = _SD_NemoDbContext.EmployeeExtensionReport.AsQueryable();

            if (companyId.HasValue)
                query = query.Where(e => e.CompanyId == companyId.Value);

            if (branchId.HasValue)
                query = query.Where(e => e.CompanyBranchId == branchId.Value);

            if (departmentId.HasValue)
                query = query.Where(e => e.DepartmentId == departmentId.Value);

            if (designationId.HasValue)
                query = query.Where(e => e.DesignationId == designationId.Value);

            if (status.HasValue)
                query = query.Where(e => e.Status == status.Value);

            var data = await query
                .Select(e => new EmployeeExtensionReport
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeCode = e.EmployeeCode,
                    CompanyBranchName = e.CompanyBranchName,
                    DepartmentName = e.DepartmentName,
                    DesignationName = e.DesignationName,
                    FloorNumber = e.FloorNumber,
                    SeatingType = e.SeatingType,
                    GroupLeader = e.GroupLeader,
                    ExtensionNo = e.ExtensionNo,
                    WorkPhoneNo = e.WorkPhoneNo,
                    PrimaryMobileNo = e.PrimaryMobileNo,
                    EmergencyContactNumber = e.EmergencyContactNumber,
                    EmployeeBloodGroup = e.EmployeeBloodGroup,
                    Email = e.Email,
                })
                .ToListAsync();

            return data;
        }


        //public async Task<List<EmployeeExtensionReport>> GetMenPowerReportAsync()
        //{
        //    var data = await (from e in _SD_NemoDbContext.EmployeeExtensionReport
        //                      select new EmployeeExtensionReport
        //                      {
        //                          EmployeeId = e.EmployeeId,
        //                          EmployeeName = e.EmployeeName,
        //                          EmployeeCode = e.EmployeeCode,
        //                          CompanyName = e.CompanyName,
        //                          CompanyBranchName = e.CompanyBranchName,
        //                          FatherName = e.FatherName,
        //                          EmployeeUanno = e.EmployeeUanno,
        //                          EmployeeEsino = e.EmployeeEsino,
        //                          EmployeeDob = e.EmployeeDob,
        //                          DateOfJoining = e.DateOfJoining,
        //                          DateOfExit = e.DateOfExit,
        //                          PostedInCity = e.PostedInCity,
        //                          DepartmentName = e.DepartmentName,
        //                          DesignationName = e.DesignationName,
        //                          ManagerName = e.ManagerName,
        //                          EmployeeQualification = e.EmployeeQualification,
        //                          ProfessionaleQualification = e.ProfessionaleQualification,
        //                          PreviousExperience = e.PreviousExperience,
        //                          ExperinceWithCurrentCompany = e.ExperinceWithCurrentCompany,
        //                          TotalExperience = e.TotalExperience,
        //                          Status = e.Status,

        //                      }).ToListAsync();

        //    return data;
        //}

        public async Task<List<EmployeeExtensionReport>> GetMenPowerReportAsync(
      string? branchName = null,
      string? departmentName = null,
      string? designationName = null,
      int? month = null,
      int? year = null,
      string? status = null)

        {
            var query = _SD_NemoDbContext.EmployeeExtensionReport.AsQueryable();

            if (!string.IsNullOrEmpty(branchName))
                query = query.Where(e => e.CompanyBranchName == branchName);

            if (!string.IsNullOrEmpty(departmentName))
                query = query.Where(e => e.DepartmentName == departmentName);

            if (!string.IsNullOrEmpty(designationName))
                query = query.Where(e => e.DesignationName == designationName);


            if (!string.IsNullOrEmpty(status) || month.HasValue || year.HasValue)
            {

                status = status.ToLower();

                switch (status)
                {
                    case "active":
                        query = query.Where(e => e.Status == 1);
                        break;

                    case "joined":
                        query = query.Where(e =>
                            e.DateOfJoining.HasValue &&
                            e.DateOfJoining.Value.Month == month.Value &&
                            e.DateOfJoining.Value.Year == year.Value);
                        break;

                    case "notactive":
                        query = query.Where(e => e.Status == 0);
                        break;

                    case "resigned":
                        query = query.Where(e =>
                            e.DateOfExit.HasValue &&
                            e.DateOfExit.Value.Month == month.Value &&
                            e.DateOfExit.Value.Year == year.Value);
                        break;

                    case "tillactive":
                        var tillDate = new DateTime(year.Value, month.Value, DateTime.DaysInMonth(year.Value, month.Value));

                        query = query.Where(e =>
                             e.DateOfJoining.HasValue &&
                              e.DateOfJoining.Value <= tillDate &&
                              (!e.DateOfExit.HasValue || e.DateOfExit.Value > tillDate) &&
                              (e.DateOfExit == null || e.DateOfJoining <= e.DateOfExit)); // ensure logical data
                        break;
                }
            }
            else if (month.HasValue && year.HasValue)
            {
                query = query.Where(e =>
                    (e.DateOfJoining.HasValue &&
                     e.DateOfJoining.Value.Month == month.Value &&
                     e.DateOfJoining.Value.Year == year.Value) ||
                    (e.DateOfExit.HasValue &&
                     e.DateOfExit.Value.Month == month.Value &&
                     e.DateOfExit.Value.Year == year.Value));
            }


            //if (!string.IsNullOrEmpty(status))
            //{
            //    status = status.ToLower();

            //    if (status == "active")
            //    {
            //        query = query.Where(e => e.Status == 1);
            //    }
            //    else if (status == "notactive")
            //    {
            //        query = query.Where(e => e.Status == 0);
            //    }

            //    else if (status == "tillactive" && month.HasValue && year.HasValue)
            //    {
            //        var tillDate = new DateTime(year.Value, month.Value, DateTime.DaysInMonth(year.Value, month.Value));

            //        query = query.Where(e =>
            //                  e.DateOfJoining.HasValue &&
            //                  e.DateOfJoining.Value <= tillDate &&
            //                  (!e.DateOfExit.HasValue || e.DateOfExit.Value > tillDate) &&
            //                  (e.DateOfExit == null || e.DateOfJoining <= e.DateOfExit) // ensure logical data
            //        );
            //    }

            //}
            //else
            //{
            //    if (month.HasValue && year.HasValue)
            //    {
            //    query = query.Where(e =>
            //        (e.DateOfJoining.HasValue && e.DateOfJoining.Value.Month == month.Value && e.DateOfJoining.Value.Year == year.Value) ||
            //        (e.DateOfExit.HasValue && e.DateOfExit.Value.Month == month.Value && e.DateOfExit.Value.Year == year.Value));
            //    }
            //}


            // Only project specific columns
            return await query.Select(e => new EmployeeExtensionReport
            {
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                EmployeeCode = e.EmployeeCode,
                CompanyName = e.CompanyName,
                CompanyBranchName = e.CompanyBranchName,
                DepartmentName = e.DepartmentName,
                DesignationName = e.DesignationName,
                DateOfJoining = e.DateOfJoining,
                DateOfExit = e.DateOfExit,
                FatherName = e.FatherName,
                EmployeeUanno = e.EmployeeUanno,
                EmployeeEsino = e.EmployeeEsino,
                EmployeeDob = e.EmployeeDob,
                PostedInCity = e.PostedInCity,
                ManagerName = e.ManagerName,
                EmployeeQualification = e.EmployeeQualification,
                ProfessionaleQualification = e.ProfessionaleQualification,
                PreviousExperience = e.PreviousExperience,
                ExperinceWithCurrentCompany = e.ExperinceWithCurrentCompany,
                TotalExperience = e.TotalExperience,
                Status = e.Status,

            }).ToListAsync();
        }





        public async Task<List<PFAndESIReport>> GetEmployeePFReport()
        {
            var data = await (from e in _SD_NemoDbContext.PFAndESIReport
                              select new PFAndESIReport
                              {
                                  SalaryId = e.SalaryId,
                                  EmployeeId = e.EmployeeId,
                                  EmployeeCode = e.EmployeeCode,
                                  PayCode = e.PayCode,
                                  EmployeeName = e.EmployeeName,
                                  TotalDaysPayable = e.TotalDaysPayable,
                                  BranchName = e.BranchName,
                                  DepartmentName = e.DepartmentName,
                                  DesignationName = e.DesignationName,
                                  UAN = e.UAN,
                                  PF = e.PF,
                                  PAN = e.PAN,
                                  SalaryMonth = e.SalaryMonth,
                                  SalaryYear = e.SalaryYear,
                                  NCP_Days = e.NCP_Days,
                                  MonthlySalaryAmount = e.MonthlySalaryAmount,
                                  Basic_Amount = e.Basic_Amount,
                                  EPF_Wages = e.EPF_Wages,
                                  PF_EE_Amount = e.PF_EE_Amount,
                                  PF_ER_Amount = e.PF_ER_Amount,
                                  EPS_Amount = e.EPS_Amount,
                                  PF_Admin = e.PF_Admin,
                                  EDLI_Amount = e.EDLI_Amount,
                                  VPF_Amount = e.VPF_Amount,
                                  CompanyPfNo = e.CompanyPfNo,
                                  TotalPFContribution = e.TotalPFContribution

                              }).ToListAsync();

            return data;
        }





        public async Task<List<PFAndESIReport>> GetESIReport()
        {
            var data = await (from e in _SD_NemoDbContext.PFAndESIReport
                              where e.ESI_EE != null && e.ESI_EE != 0

                              select new PFAndESIReport
                              {
                                  SalaryId = e.SalaryId,
                                  EmployeeId = e.EmployeeId,
                                  EmployeeCode = e.EmployeeCode,
                                  PayCode = e.PayCode,
                                  EmployeeName = e.EmployeeName,
                                  TotalDaysPayable = e.TotalDaysPayable,
                                  CompanyEsiNo = e.CompanyEsiNo,
                                  BranchName = e.BranchName,
                                  DepartmentName = e.DepartmentName,
                                  DesignationName = e.DesignationName,
                                  UAN = e.UAN,
                                  ESI = e.ESI,
                                  PF = e.PF,
                                  PAN = e.PAN,
                                  SalaryMonth = e.SalaryMonth,
                                  SalaryYear = e.SalaryYear,
                                  MonthlySalaryAmount = e.MonthlySalaryAmount,
                                  Basic_Amount = e.Basic_Amount,
                                  ESI_EE = e.ESI_EE,
                                  ESI_ER = e.ESI_ER,
                                  TotalESIContribution = e.TotalESIContribution,

                              }).ToListAsync();

            return data;
        }

        /// <summary>
        /// Gets distinct month and year combinations from Employee PF Report data
        /// This method retrieves all unique month and year combinations from the PF report data
        /// </summary>
        /// <returns>List of distinct month and year DTOs</returns>
        public async Task<List<MonthYearDTO>> GetEmployeePFReportDistinctMonthYear()
        {
            // Query to get distinct month and year combinations from PF report data
            // Using GroupBy for better EF Core translation to SQL
            var distinctMonthYear = await (from e in _SD_NemoDbContext.PFAndESIReport
                                           where e.SalaryMonth != null && e.SalaryYear != null
                                           group e by new { e.SalaryMonth, e.SalaryYear } into g
                                           select new MonthYearDTO
                                           {
                                               Month = g.Key.SalaryMonth,
                                               SalaryYear = g.Key.SalaryYear
                                           })
                                          .OrderBy(x => x.SalaryYear)
                                          .ThenBy(x => x.Month)
                                          .ToListAsync();

            return distinctMonthYear;
        }

        /// <summary>
        /// Gets distinct month and year combinations from ESI Report data
        /// This method retrieves all unique month and year combinations from the ESI report data
        /// where ESI_EE is not null and not zero
        /// </summary>
        /// <returns>List of distinct month and year DTOs</returns>
        public async Task<List<MonthYearDTO>> GetESIReportDistinctMonthYear()
        {
            // Query to get distinct month and year combinations from ESI report data
            // Filtering by ESI_EE != null && ESI_EE != 0 (same as GetESIReport method)
            // Using GroupBy for better EF Core translation to SQL
            var distinctMonthYear = await (from e in _SD_NemoDbContext.PFAndESIReport
                                           where e.ESI_EE != null && e.ESI_EE != 0
                                                 && e.SalaryMonth != null && e.SalaryYear != null
                                           group e by new { e.SalaryMonth, e.SalaryYear } into g
                                           select new MonthYearDTO
                                           {
                                               Month = g.Key.SalaryMonth,
                                               SalaryYear = g.Key.SalaryYear
                                           })
                                          .OrderBy(x => x.SalaryYear)
                                          .ThenBy(x => x.Month)
                                          .ToListAsync();

            return distinctMonthYear;
        }




        public async Task<List<SalarySummaryDTO>> GetSalarySummaries()
        {
            var result = await _SD_NemoDbContext.Salaries
                .GroupBy(s => new
                {
                    s.EmployeeId,
                    s.EmployeeBasicDetail.EmployeeFirstName,
                    s.EmployeeBasicDetail.EmployeeLastName
                })
                .Select(g => new SalarySummaryDTO
                {
                    EmployeeId = g.Key.EmployeeId,
                    EmployeeFirstName = g.Key.EmployeeFirstName,
                    EmployeeLastName = g.Key.EmployeeLastName,
                    Salaries = g.Select(s => new MonthYearDTO
                    {
                        Month = s.Month,
                        SalaryYear = s.SalaryYear
                    }).ToList()
                })
                .ToListAsync();

            return result;
        }


        public async Task<List<SalarybranchDto>> GetSalaryDetail(Guid? companyBranchId = null)
        {
            var result = await _SD_NemoDbContext.Salaries
                  .Where(s => companyBranchId == null || companyBranchId == Guid.Empty || s.BranchId == companyBranchId)
                .GroupBy(s => new
                {
                    s.BranchId,
                    s.CompanyBranch.CompanyBranchName
                })
                .Select(g => new SalarybranchDto
                {
                    BranchId = g.Key.BranchId,
                    BranchName = g.Key.CompanyBranchName,

                    Salaries = g
                        .Select(s => new { s.Month, s.SalaryYear })
                        .Distinct()
                        .Select(x => new Branchdto
                        {
                            Month = x.Month,
                            SalaryYear = x.SalaryYear
                        })
                        .ToList()
                })
                .ToListAsync();
            return result;
        }




        //public async Task<List<EmployeeLoanReportDto>> GetEmployeeLoanReportAsync(Guid? branchId = null, int? month = null, int? year = null)
        //{
        //    var query = from loanPay in _SD_NemoDbContext.EmployeeLoanPayments
        //                join emp in _SD_NemoDbContext.EmployeeBasicDetails on loanPay.EmployeeId equals emp.EmployeeId
        //                join loan in _SD_NemoDbContext.Loans on loanPay.LoanId equals loan.LoanId
        //                join loanDue in _SD_NemoDbContext.EmployeeLoanDues on loanPay.EmployeeLoanPaymentId equals loanDue.EmployeeLoanPayementId
        //                where loanPay.LoanStatus == "Open"
        //                select new { loanPay, emp, loan, loanDue };

        //    // Filter by BranchId if provided
        //    if (branchId.HasValue)
        //    {
        //        query = query.Where(x => x.emp.CompanyBranchId == branchId.Value);
        //    }

        //    // Filter by DueDate Month and Year if provided
        //    if (month.HasValue && year.HasValue)
        //    {
        //        query = query.Where(x => x.loanDue.DueDate.HasValue &&
        //                                 x.loanDue.DueDate.Value.Month == month.Value &&
        //                                 x.loanDue.DueDate.Value.Year == year.Value);
        //    }

        //    // Project the result into DTO
        //    var report = await query.Select(x => new EmployeeLoanReportDto
        //    {
        //        EmployeeLoanPaymentId = x.loanPay.EmployeeLoanPaymentId,
        //        EmployeeId = x.emp.EmployeeId,
        //        EmployeeCode = x.emp.EmployeeCode,
        //        EmployeeName = x.emp.EmployeeFirstName + " " +
        //                       (string.IsNullOrEmpty(x.emp.EmployeeMiddleName) ? "" : x.emp.EmployeeMiddleName + " ") +
        //                       x.emp.EmployeeLastName,
        //        LoanId = x.loan.LoanId,
        //        LoanName = x.loan.LoanName,
        //        //LoanAmount = x.loanPay.LoanAmount,
        //        Balance = x.loanPay.Balance,
        //        EmployeeLoanDueId = x.loanDue.EmployeeLoanDueId,
        //        DueDate = x.loanDue.DueDate,
        //        InstallmentAmountDue = x.loanDue.InstallmentAmountDue,
        //        ModeOfPayment = x.loanDue.ModeOfPayment,
        //        Remarks = x.loanDue.Remarks,
        //        RecoverdAmount = _SD_NemoDbContext.EmployeeLoanRecoveries
        //            .Where(r => r.EmployeeLoanDueId == x.loanDue.EmployeeLoanDueId)
        //            .Sum(r => (decimal?)r.AmountRecovered) ?? 0,
        //        LoanStatus = x.loanPay.LoanStatus
        //    }).ToListAsync();

        //    return report;
        //}



        public async Task<List<EmployeeLoanReportDto>> GetEmployeeLoanReportAsync(Guid? branchId = null, int? month = null, int? year = null)

        {

            var query = from loanPay in _SD_NemoDbContext.EmployeeLoanPayments

                        join emp in _SD_NemoDbContext.EmployeeBasicDetails on loanPay.EmployeeId equals emp.EmployeeId

                        join loan in _SD_NemoDbContext.Loans on loanPay.LoanId equals loan.LoanId

                        join loanDue in _SD_NemoDbContext.EmployeeLoanDues on loanPay.EmployeeLoanPaymentId equals loanDue.EmployeeLoanPayementId

                        where loanPay.LoanStatus == "Open"

                        select new { loanPay, emp, loan, loanDue };

            if (branchId.HasValue)

            {

                query = query.Where(x => x.emp.CompanyBranchId == branchId.Value);

            }

            var rawList = await query.Select(x => new

            {
                x.loanPay,

                x.emp,

                x.loan,

                x.loanDue,

                DueMonth = x.loanDue.DueDate.Value.Month,

                DueYear = x.loanDue.DueDate.Value.Year,

                InstallmentDue = x.loanDue.InstallmentAmountDue ?? 0,

                RecoveredAmount = _SD_NemoDbContext.EmployeeLoanRecoveries

                    .Where(r => r.EmployeeLoanDueId == x.loanDue.EmployeeLoanDueId)

                    .Sum(r => (decimal?)r.AmountRecovered) ?? 0

            }).ToListAsync();

            var groupedData = rawList.GroupBy(x => new { x.emp.EmployeeId, x.loan.LoanId }).ToList();

            var reportList = new List<EmployeeLoanReportDto>();

            foreach (var group in groupedData)

            {

                decimal openingBalance = group.First().loanPay.LoanAmount;

                var monthWiseRecords = group.OrderBy(x => x.DueYear).ThenBy(x => x.DueMonth).ToList();

                foreach (var record in monthWiseRecords)

                {

                    decimal closingBalance = openingBalance - record.InstallmentDue;

                    var dto = new EmployeeLoanReportDto

                    {

                        EmployeeLoanPaymentId = record.loanPay.EmployeeLoanPaymentId,

                        EmployeeId = record.emp.EmployeeId,

                        EmployeeCode = record.emp.EmployeeCode,

                        EmployeeName = record.emp.EmployeeFirstName + " " +

                                       (string.IsNullOrEmpty(record.emp.EmployeeMiddleName) ? "" : record.emp.EmployeeMiddleName + " ") +

                                       record.emp.EmployeeLastName,

                        LoanId = record.loan.LoanId,

                        LoanName = record.loan.LoanName,

                        Balance = closingBalance,

                        EmployeeLoanDueId = record.loanDue.EmployeeLoanDueId,

                        DueDate = record.loanDue.DueDate,

                        InstallmentAmountDue = record.InstallmentDue,

                        ModeOfPayment = record.loanDue.ModeOfPayment,

                        Remarks = record.loanDue.Remarks,

                        RecoverdAmount = record.RecoveredAmount,

                        LoanStatus = record.loanPay.LoanStatus,

                        DeductionThisMonth = record.RecoveredAmount,

                        OpeningBalance = openingBalance,

                        ClosingBalance = closingBalance

                    };

                    reportList.Add(dto);

                    openingBalance = closingBalance;

                }

            }

            if (month.HasValue && year.HasValue)

            {

                reportList = reportList

                    .Where(r => r.DueDate.HasValue &&

                                r.DueDate.Value.Month == month.Value &&

                                r.DueDate.Value.Year == year.Value)

                    .ToList();

            }

            return reportList;

        }



        public async Task<IncrementLetterDto> GetIncrementLetterAsync(Guid employeeId, string financialYear)
        {
            var financialStart = DateTime.Parse(financialYear.Split('-')[0] + "-04-01");
            var financialEnd = DateTime.Parse(financialYear.Split('-')[1] + "-03-31");

            var employee = await _SD_NemoDbContext.EmployeeBasicDetails
                 .Include(e => e.AddressDetailes)
                    .ThenInclude(a => a.City)
                   .Include(e => e.AddressDetailes)
                   .ThenInclude(a => a.State)
                   .Include(e => e.AddressDetailes)
                   .ThenInclude(a => a.Country)
                   .Include(e => e.Designation)
                   .Include(e => e.Department)
                   .Include(e => e.Company)
                .Include(e => e.CompanyBranch)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId && e.Status == 1);

            if (employee == null) return null;

            var ctc = await _SD_NemoDbContext.EmployeeCtcs
                .Where(x => x.EmployeeId == employeeId && x.Status == 1
                    && x.EffectiveDate >= financialStart && x.EffectiveDate <= financialEnd)
                .OrderByDescending(x => x.EffectiveDate)
                .FirstOrDefaultAsync();


            if (ctc == null) return null;

            //var ctcDetails = await _SD_NemoDbContext.EmployeeCtcDetails
            //    .Where(x => x.EmployeeCtcId == ctc.EmployeeCtcId && x.Status == 1)
            //    .Include(x => x.PayHead)
            //        .ThenInclude(ph => ph.PayHeadGroup)
            //    .ToListAsync();

            var ctcDetails = await _SD_NemoDbContext.EmployeeCtcDetails
    .Where(x => x.EmployeeCtcId == ctc.EmployeeCtcId && x.Status == 1)
    .Select(x => new
    {
        x.EmployeeCtcDetailId,
        x.EmployeeCtcId,
        x.Value,
        x.Status,
        PayHead = x.PayHead.PayHeadType == "Earning" ? new
        {
            x.PayHead.PayHeadId,
            x.PayHead.PayHeadName,
            x.PayHead.PayHeadType,
            PayHeadGroup = new
            {
                x.PayHead.PayHeadGroup.PayHeadGroupId,
                x.PayHead.PayHeadGroup.PayHeadGroupName
            }
        } : null
    })
    .Where(x => x.PayHead != null) // Filter out null PayHeads
    .ToListAsync();


            var payheadGroup = ctcDetails.FirstOrDefault()?.PayHead?.PayHeadGroup?.PayHeadGroupName;

            var payheads = ctcDetails.Select(d => new PayheadValueDto
            {
                PayheadName = d.PayHead?.PayHeadName,
                PayHeadGroupName = d.PayHead.PayHeadGroup.PayHeadGroupName,
                Value = d.Value
                //this is imp code changes by priyanshu
            }).ToList();

            return new IncrementLetterDto
            {
                EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeLastName}",
                EmployeeCode = employee.EmployeeCode,
                Address = employee.AddressDetailes?.FirstOrDefault()?.AddressLine,
                City = employee.AddressDetailes.Select(c => c.City != null ? c.City.LocationName : null).FirstOrDefault(),
                State = employee.AddressDetailes.FirstOrDefault()?.State?.LocationName,
                EffectiveDate = ctc.EffectiveDate,
                CtcAmount = ctc.CtcAmount,
                PayheadGroup = payheadGroup,
                Payheads = payheads,
                Designation = employee.Designation?.DesignationName,
                Department = employee.Department.DepartmentName,
                FinancialYear = financialYear,
                CompanyName = employee.Company?.CompanyName,
                BranchName = employee.CompanyBranch?.CompanyBranchName
            };
        }


        public async Task<List<IncrementLetterDto>> GetAllIncrementLettersAsync()
        {
            var employees = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(e => e.AddressDetailes)
                    .ThenInclude(a => a.City)
                .Include(e => e.AddressDetailes)
                    .ThenInclude(a => a.State)
                .Include(e => e.AddressDetailes)
                    .ThenInclude(a => a.Country)
                .Include(e => e.Designation)
                .Include(e => e.Department)
                .Include(e => e.Company)
                .Include(e => e.CompanyBranch)
                .Where(e => e.Status == 1)
                .ToListAsync();

            var incrementLetters = new List<IncrementLetterDto>();

            foreach (var employee in employees)
            {
                var ctc = await _SD_NemoDbContext.EmployeeCtcs
                    .Where(x => x.EmployeeId == employee.EmployeeId && x.Status == 1)
                    .OrderByDescending(x => x.EffectiveDate)
                    .FirstOrDefaultAsync();

                if (ctc == null) continue;

                //var ctcDetails = await _SD_NemoDbContext.EmployeeCtcDetails
                //    .Where(x => x.EmployeeCtcId == ctc.EmployeeCtcId && x.Status == 1)
                //    .Include(x => x.PayHead)
                //        .ThenInclude(ph => ph.PayHeadGroup)
                //    .ToListAsync();
                var ctcDetails = await _SD_NemoDbContext.EmployeeCtcDetails
    .Where(x => x.EmployeeCtcId == ctc.EmployeeCtcId
                && x.Status == 1
                && x.PayHead.PayHeadType == "Earning") // Filter by PayHeadType
    .Include(x => x.PayHead)
        .ThenInclude(ph => ph.PayHeadGroup)
    .ToListAsync();


                var payheadGroup = ctcDetails.FirstOrDefault()?.PayHead?.PayHeadGroup?.PayHeadGroupName;

                var payheads = ctcDetails.Select(d => new PayheadValueDto
                {
                    PayheadName = d.PayHead?.PayHeadName,
                    PayHeadGroupName = d.PayHead.PayHeadGroup.PayHeadGroupName,
                    Value = d.Value
                }).ToList();

                incrementLetters.Add(new IncrementLetterDto
                {
                    EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeLastName}",
                    EmployeeCode = employee.EmployeeCode,
                    Address = employee.AddressDetailes?.FirstOrDefault()?.AddressLine,
                    City = employee.AddressDetailes.Select(c => c.City != null ? c.City.LocationName : null).FirstOrDefault(),
                    State = employee.AddressDetailes.FirstOrDefault()?.State?.LocationName,
                    EffectiveDate = ctc.EffectiveDate,
                    CtcAmount = ctc.CtcAmount,
                    PayheadGroup = payheadGroup,
                    Payheads = payheads,
                    Designation = employee.Designation?.DesignationName,
                    Department = employee.Department.DepartmentName,
                    FinancialYear = $"{ctc.EffectiveDate.Year}-{ctc.EffectiveDate.AddYears(1).Year}",
                    CompanyName = employee.Company?.CompanyName,
                    BranchName = employee.CompanyBranch?.CompanyBranchName
                });
            }

            return incrementLetters;
        }


        //public async Task<List<SalaryComponentDto>> GetSalaryComponentByEmployeeIdAsync(Guid employeeId)
        //{
        //    var result = await (from eb in _SD_NemoDbContext.EmployeeBasicDetails
        //                        join ec in _SD_NemoDbContext.EmployeeCtcs on eb.EmployeeId equals ec.EmployeeId
        //                        join ecd in _SD_NemoDbContext.EmployeeCtcDetails on ec.EmployeeCtcId equals ecd.EmployeeCtcId
        //                        join ph in _SD_NemoDbContext.PayHeads on ecd.PayHeadId equals ph.PayHeadId
        //                        where eb.EmployeeId == employeeId && ph.PayHeadName == "Basic"
        //                        select new SalaryComponentDto
        //                        {
        //                            EmployeeFirstName = eb.EmployeeFirstName,
        //                            EmployeeLastname = eb.EmployeeLastName,
        //                            DateOfJoining = eb.DateOfJoining,
        //                            DateOfExit = eb.DateOfExit,
        //                            PayHeadName = ph.PayHeadName,
        //                            Value = ecd.Value
        //                        }).ToListAsync();

        //    return result;
        //}




        public async Task<List<SalaryComponentDto>> GetSalaryComponentByEmployeeIdAsync(Guid employeeId)
        {
            var existingComponents = await (from eb in _SD_NemoDbContext.EmployeeBasicDetails
                                            join ec in _SD_NemoDbContext.EmployeeCtcs on eb.EmployeeId equals ec.EmployeeId
                                            join ecd in _SD_NemoDbContext.EmployeeCtcDetails on ec.EmployeeCtcId equals ecd.EmployeeCtcId
                                            join ph in _SD_NemoDbContext.PayHeads on ecd.PayHeadId equals ph.PayHeadId
                                            where eb.EmployeeId == employeeId &&
                                                  (ph.PayHeadName == "Basic" || ph.PayHeadName == "DA" || ph.PayHeadName == "Commission")
                                            select new SalaryComponentDto
                                            {
                                                EmployeeId = eb.EmployeeId,
                                                EmployeeFirstName = eb.EmployeeFirstName,
                                                EmployeeLastname = eb.EmployeeLastName,
                                                DateOfJoining = eb.DateOfJoining,
                                                DateOfExit = eb.DateOfExit,
                                                PayHeadName = ph.PayHeadName,
                                                Value = ecd.Value
                                            }).ToListAsync();

            var requiredPayHeads = new List<string> { "Basic", "DA", "Commission" };

            foreach (var head in requiredPayHeads)
            {
                if (!existingComponents.Any(x => x.PayHeadName == head))
                {
                    var baseDetail = existingComponents.FirstOrDefault();

                    existingComponents.Add(new SalaryComponentDto
                    {
                        EmployeeId = baseDetail?.EmployeeId ?? employeeId,
                        EmployeeFirstName = baseDetail?.EmployeeFirstName,
                        EmployeeLastname = baseDetail?.EmployeeLastname,
                        DateOfJoining = baseDetail?.DateOfJoining,
                        DateOfExit = baseDetail?.DateOfExit,
                        PayHeadName = head,
                        Value = 0
                    });
                }
            }

            return existingComponents;
        }



        public async Task<List<SalaryComponentDto>> GetAllEmployeesSalaryComponentsAsync()
        {
            var allComponents = await (from eb in _SD_NemoDbContext.EmployeeBasicDetails
                                       join ec in _SD_NemoDbContext.EmployeeCtcs on eb.EmployeeId equals ec.EmployeeId
                                       join ecd in _SD_NemoDbContext.EmployeeCtcDetails on ec.EmployeeCtcId equals ecd.EmployeeCtcId
                                       join ph in _SD_NemoDbContext.PayHeads on ecd.PayHeadId equals ph.PayHeadId
                                       where (ph.PayHeadName == "Basic" || ph.PayHeadName == "DA" || ph.PayHeadName == "Commission")
                                       select new SalaryComponentDto
                                       {
                                           EmployeeId = eb.EmployeeId,
                                           EmployeeFirstName = eb.EmployeeFirstName,
                                           EmployeeLastname = eb.EmployeeLastName,
                                           DateOfJoining = eb.DateOfJoining,
                                           DateOfExit = eb.DateOfExit,
                                           PayHeadName = ph.PayHeadName,
                                           Value = ecd.Value
                                       }).ToListAsync();

            return allComponents;
        }



        public async Task AddDaAndCommissionAsync(SalaryComponentPostDto dto)
        {
            var employee = await _SD_NemoDbContext.EmployeeBasicDetails.FindAsync(dto.EmployeeId);

            if (employee != null && dto.DateOfExit.HasValue)
            {
                employee.DateOfExit = dto.DateOfExit;
                _SD_NemoDbContext.EmployeeBasicDetails.Update(employee);
            }

            var daPayHead = await _SD_NemoDbContext.PayHeads.FirstOrDefaultAsync(p => p.PayHeadName == "DA");
            var commPayHead = await _SD_NemoDbContext.PayHeads.FirstOrDefaultAsync(p => p.PayHeadName == "Commission");

            if (daPayHead != null)
            {
                _SD_NemoDbContext.EmployeeCtcDetails.Add(new EmployeeCtcDetail
                {
                    EmployeeCtcId = Guid.NewGuid(),
                    PayHeadId = daPayHead.PayHeadId,
                    Value = dto.DA,
                    CreatedDate = DateTime.Now
                });
            }

            if (commPayHead != null)
            {
                _SD_NemoDbContext.EmployeeCtcDetails.Add(new EmployeeCtcDetail
                {
                    EmployeeCtcId = Guid.NewGuid(),
                    PayHeadId = commPayHead.PayHeadId,
                    Value = dto.Commission,
                    CreatedDate = DateTime.Now
                });
            }

            await _SD_NemoDbContext.SaveChangesAsync();
        }




        public async Task<GratuityRule> AddGratuityRules(GratuityRule gratuity)
        {
            _SD_NemoDbContext.GratuityRules.Add(gratuity);
            await _SD_NemoDbContext.SaveChangesAsync();
            return gratuity;
        }



        public async Task UpdateAttendenceAsync(GratuityRule rule)
        {
            _SD_NemoDbContext.GratuityRules.Update(rule);
            await _SD_NemoDbContext.SaveChangesAsync();
        }


        public async Task<GratuityRule> GetGratuityRuleByIdAsync(Guid id)
        {
            var data = await _SD_NemoDbContext.GratuityRules
                                              .FirstOrDefaultAsync(a => a.Id == id);

            return data;
        }




        public List<GratuityRule> GetAllGraruitiesRules()
        {
            var result = _SD_NemoDbContext;
            return result.GratuityRules.ToList();
        }



        public async Task<Gratuity> AddGratuityAsync(Gratuity gratuity)
        {
            _SD_NemoDbContext.Gratuities.Add(gratuity);
            await _SD_NemoDbContext.SaveChangesAsync();
            return gratuity;
        }










        public async Task<List<GratuityGetDto>> GetAllGratuitiesAsync()
        {
            var result = await (from g in _SD_NemoDbContext.Gratuities
                                join e in _SD_NemoDbContext.EmployeeBasicDetails on g.EmployeeId equals e.EmployeeId
                                join p in _SD_NemoDbContext.GratuityRules on g.GratuityRuleId equals p.Id
                                select new GratuityGetDto
                                {
                                    GratuityId = g.GratuityId,
                                    ServicePeriod = g.ServicePeriod,
                                    LastSalary = g.LastSalary,
                                    FinalAmount = g.FinalAmount,
                                    Status = g.Status,
                                    EmployeeId = g.EmployeeId,
                                    EmployeeName = e.EmployeeFirstName + " " + e.EmployeeLastName,
                                    GratuityRuleId = p.Id
                                }).ToListAsync();

            return result;
        }




        public async Task<List<GratuityGetDto>> GetGratuitiesByEmployeeIdAsync(Guid employeeId)
        {
            var result = await (from g in _SD_NemoDbContext.Gratuities
                                join e in _SD_NemoDbContext.EmployeeBasicDetails on g.EmployeeId equals e.EmployeeId
                                join p in _SD_NemoDbContext.GratuityRules on g.GratuityRuleId equals p.Id
                                where g.EmployeeId == employeeId
                                select new GratuityGetDto
                                {
                                    GratuityId = g.GratuityId,
                                    ServicePeriod = g.ServicePeriod,
                                    LastSalary = g.LastSalary,
                                    FinalAmount = g.FinalAmount,
                                    Status = g.Status,
                                    EmployeeId = g.EmployeeId,
                                    EmployeeName = e.EmployeeFirstName + " " + e.EmployeeLastName,
                                    GratuityRuleId = p.Id
                                }).ToListAsync();

            return result;
        }



        public async Task<List<EmployeePersonalDetail>> EmployeeBasicDetailAndPersonalListFiltered(
                        Guid? branchId, Guid? departmentId, Guid? designationId, string? orderBy, string? groupBy)
        {
            var query = _SD_NemoDbContext.EmployeePersonalDetails
                .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Designation)
                .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Department)
                .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.CompanyBranch)
                .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.Company)
                .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.EmployeeContactDetails)
                .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.EmployeeStatutoryIdentityNo)
                .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.EmployeeBankDetails)
                .Include(e => e.EmployeeBasicDetail).ThenInclude(d => d.AddressDetailes)
                .AsQueryable();

            // ✅ Only Active Employees
            query = query.Where(e => e.EmployeeBasicDetail.Status == 1);

            // ✅ Apply Filters (optional)
            if (branchId.HasValue)
                query = query.Where(e => e.EmployeeBasicDetail.CompanyBranchId == branchId.Value);

            if (departmentId.HasValue)
                query = query.Where(e => e.EmployeeBasicDetail.DepartmentId == departmentId.Value);

            if (designationId.HasValue)
                query = query.Where(e => e.EmployeeBasicDetail.DesignationId == designationId.Value);

            if (!string.IsNullOrEmpty(orderBy))
            {
                switch (orderBy.ToLower())
                {
                    case "department":
                        query = query.OrderBy(e => e.EmployeeBasicDetail.Department.DepartmentName);
                        break;
                    case "designation":
                        query = query.OrderBy(e => e.EmployeeBasicDetail.Designation.DesignationName);
                        break;
                    case "employeename":
                        query = query.OrderBy(e => e.EmployeeBasicDetail.EmployeeFirstName + " " + e.EmployeeBasicDetail.EmployeeLastName);
                        break;
                }
            }

            // ✅ Apply GroupBy
            if (!string.IsNullOrEmpty(groupBy))
            {
                switch (groupBy.ToLower())
                {
                    case "department":
                        return await query
                            .GroupBy(e => e.EmployeeBasicDetail.Department.DepartmentName)
                            .SelectMany(g => g) // flatten group
                            .ToListAsync();

                    case "designation":
                        return await query
                            .GroupBy(e => e.EmployeeBasicDetail.Designation.DesignationName)
                            .SelectMany(g => g)
                            .ToListAsync();
                }
            }


            return await query.AsNoTracking().ToListAsync();
        }





    }
}


