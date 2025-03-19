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






        public List<Salary> SalaryReportList()
        {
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


        public async Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync()
        {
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
            var data = await (from e in _SD_NemoDbContext.PFAndESIReport
                              select new PFAndESIReport
                              {
                                  SalaryId  = e.SalaryId,
                                  EmployeeId = e.EmployeeId,
                                  EmployeeCode = e.EmployeeCode,
                                  EmployeeName = e.EmployeeName,
                                  CompanyBranchName = e.CompanyBranchName,
                                  DepartmentName = e.DepartmentName,
                                  DesignationName =e.DesignationName,
                                  EmployeeUanno = e.EmployeeUanno,
                                  EmployeeEsino = e.EmployeeEsino,
                                  EmployeePfno =e.EmployeePfno,
                                  EmployeePanno = e.EmployeePanno,
                                  SalaryMonth =e.SalaryMonth,
                                  SalaryYear = e.SalaryYear,
                                  BasicAmount =e.BasicAmount,
                                  EmployeePF = e.EmployeerPF,
                                  EmployeerPF = e.EmployeerPF,
                                  EPS = e.EPS,
                                  PFAdmin = e.PFAdmin,
                                  EDLI = e.EDLI,
                                  VPF = e.VPF,
                                  TotalPFContribution = e.TotalPFContribution


                              }).ToListAsync();

            return data;
        }


        public async Task<List<PFAndESIReport>> GetESIReport()
        {
            var data = await (from e in _SD_NemoDbContext.PFAndESIReport
                              select new PFAndESIReport
                              {
                                  SalaryId = e.SalaryId,
                                  EmployeeId = e.EmployeeId,
                                  EmployeeCode = e.EmployeeCode,
                                  EmployeeName = e.EmployeeName,
                                  CompanyBranchName = e.CompanyBranchName,
                                  DepartmentName = e.DepartmentName,
                                  DesignationName = e.DesignationName,
                                  EmployeeUanno = e.EmployeeUanno,
                                  EmployeeEsino = e.EmployeeEsino,
                                  EmployeePfno = e.EmployeePfno,
                                  EmployeePanno = e.EmployeePanno,
                                  SalaryMonth = e.SalaryMonth,
                                  SalaryYear = e.SalaryYear,
                                  BasicAmount = e.BasicAmount,
                                  EmployeeESI =e.EmployeeESI,
                                  EmployeerESI = e.EmployeerESI,
                                  TotalESIContribution = e.TotalESIContribution,

                              }).ToListAsync();

            return data;
        }



    }

}
