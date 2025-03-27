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

namespace SD.Nemo.DAL.Repositories
{
    public class Report_DL : IReport_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public Report_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public List<Department> DepartmentReportList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.Departments.ToList();
        }

        public List<Designation> DesignationReportList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.Designations.ToList();
        }


        public List<EmployeeBasicDetail> EmployeeReportList()
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            var tableNames = _SD_NemoDbContext.Model.GetEntityTypes()
                .Select(t => t.GetTableName())
                .ToList();
            return tableNames;
        }

        public async Task<Dictionary<string, List<string>>> GetAllTableColumnsAsync()
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            return await _SD_NemoDbContext.EmployeeReports
                .Where(e => employeeIds.Contains(e.EmployeeId)
                            && departmentIds.Contains(e.DepartmentId)
                            && designationIds.Contains(e.DesignationId))
                .ToListAsync();
        }

        public List<Salary> SalaryReportList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            return _SD_NemoDbContext.Salaries
                .AsNoTracking()
                 .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(Ds => Ds.Designation)
                  .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(D => D.Department)
                 .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(C => C.Company)
                 .Include(Ed => Ed.EmployeeBasicDetail).ThenInclude(B => B.CompanyBranch)
                 .Include(B => B.EmployeeBankDetail)
                 .Include(A => A.EmployeeAttendance)
                 //  .Include(C => C.CompanyBranch)
                 .Include(Sd => Sd.SalaryDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
                 .Include(Sd => Sd.SalaryDetails).ThenInclude(Ec => Ec.EmployeeCtcDetail)
                .Include(Sl => Sl.SalaryLoanRecoveries)
                .ThenInclude(El => El.EmployeeLoanRecovery)
                .ThenInclude(D => D.EmployeeLoanDue).ThenInclude(P => P.EmployeeLoanPayment).ThenInclude(L => L.Loan).ThenInclude(P => P.PayHead)


                .ToList();
        }

        public List<EmployeeContactDetail> EmployeeContactdetailReport()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeContactDetails
                .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Department)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.CompanyBranch)
                   .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.Company)


                .ToList();
        }

        public List<EmployeeEducationDetail> EmployeeEducationDetailReport()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeEducationDetails
                  .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Department)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.CompanyBranch)
                   .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.Company)

                .ToList();
        }

        public List<EmployeeNominee> EmployeeNomnieDetailReport()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeNominees
                .Include(Nt => Nt.EmployeeNomineeType)
                .Include(F => F.EmployeeFamilyDetail).ThenInclude(Fd => Fd.EmployeeContactDetailsFamilies)
                  .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Department)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.CompanyBranch)
                   .Include(E => E.EmployeeBasicDetail).ThenInclude(B => B.Company)

                .ToList();
        }

        public List<EmployeeFamilyDetail> EmployeeFamilyDetailReport()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilyDetails
                  .Include(Fd => Fd.EmployeeContactDetailsFamilies)
                  .Include(F => F.EmployeeBasicDetail).ThenInclude(D => D.Department)
                  .Include(F => F.EmployeeBasicDetail).ThenInclude(D => D.Designation)
                  .Include(F => F.EmployeeBasicDetail).ThenInclude(D => D.CompanyBranch)
                  .Include(F => F.EmployeeBasicDetail).ThenInclude(D => D.Company)


                .ToList();
        }

        public async Task<List<Salary>> EpfReport(string? EstablishmentID, string AttendanceMonth)
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ReimbursementRequests.Where(T => T.ReimburshmentMasterId == type && T.DateOfRequest >= startDate
                        && T.DateOfRequest <= endDate)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(e => e.Department)
                 .Include(E => E.EmployeeBasicDetail).ThenInclude(e => e.Designation)
                .Include(L => L.ReimburshmentLimits)
                .ToList();
        }

        public async Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var data = await (from e in _SD_NemoDbContext.EmployeeExtensionReport
                              select new EmployeeExtensionReport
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

                              }).ToListAsync();

            return data;
        }

        public async Task<List<EmployeeExtensionReport>> GetMenPowerReportAsync()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var data = await (from e in _SD_NemoDbContext.EmployeeExtensionReport
                              select new EmployeeExtensionReport
                              {
                                  EmployeeId = e.EmployeeId,
                                  EmployeeName = e.EmployeeName,
                                  EmployeeCode = e.EmployeeCode,
                                  CompanyName = e.CompanyName,
                                  CompanyBranchName = e.CompanyBranchName,
                                  FatherName = e.FatherName,
                                  EmployeeUanno = e.EmployeeUanno,
                                  EmployeeEsino = e.EmployeeEsino,
                                  EmployeeDob = e.EmployeeDob,
                                  DateOfJoining = e.DateOfJoining,
                                  DepartmentName = e.DepartmentName,
                                  DesignationName = e.DesignationName,
                                  ManagerName = e.ManagerName,
                                  EmployeeQualification = e.EmployeeQualification,
                                  ProfessionaleQualification = e.ProfessionaleQualification,
                                  PreviousExperience = e.PreviousExperience,
                                  ExperinceWithCurrentCompany = e.ExperinceWithCurrentCompany,
                                  TotalExperience = e.TotalExperience,

                              }).ToListAsync();

            return data;
        }

        public async Task<List<PFAndESIReport>> GetEmployeePFReport()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var data = await (from e in _SD_NemoDbContext.PFAndESIReport
                              select new PFAndESIReport
                              {
                                  SalaryId  = e.SalaryId,
                                  EmployeeId = e.EmployeeId,
                                  EmployeeCode = e.EmployeeCode,
                                  EmployeeName = e.EmployeeName,
                                  BranchName = e.BranchName,
                                  DepartmentName = e.DepartmentName,
                                  DesignationName =e.DesignationName,
                                  UAN = e.UAN,
                                  ESI = e.ESI,
                                  PF =e.PF,
                                  PAN = e.PAN,
                                  SalaryMonth =e.SalaryMonth,
                                  SalaryYear = e.SalaryYear,
                                  Basic_Amount =e.Basic_Amount,
                                  PF_EE_Amount = e.PF_EE_Amount,
                                  PF_ER_Amount = e.PF_ER_Amount,
                                  EPS_Amount = e.EPS_Amount,
                                  PF_Admin = e.PF_Admin,
                                  EDLI_Amount = e.EDLI_Amount,
                                  VPF_Amount = e.VPF_Amount,
                                  TotalPFContribution = e.TotalPFContribution


                              }).ToListAsync();

            return data;
        }

        public async Task<List<PFAndESIReport>> GetESIReport()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var data = await (from e in _SD_NemoDbContext.PFAndESIReport
                              select new PFAndESIReport
                              {
                                  SalaryId = e.SalaryId,
                                  EmployeeId = e.EmployeeId,
                                  EmployeeCode = e.EmployeeCode,
                                  EmployeeName = e.EmployeeName,
                                  BranchName = e.BranchName,
                                  DepartmentName = e.DepartmentName,
                                  DesignationName = e.DesignationName,
                                  UAN = e.UAN,
                                  ESI = e.ESI,
                                  PF = e.PF,
                                  PAN = e.PAN,
                                  SalaryMonth = e.SalaryMonth,
                                  SalaryYear = e.SalaryYear,
                                  Basic_Amount = e.Basic_Amount,
                                  ESI_EE = e.ESI_EE,
                                  ESI_ER = e.ESI_ER,
                                  TotalESIContribution = e.TotalESIContribution,

                              }).ToListAsync();

            return data;
        }

    }

}
