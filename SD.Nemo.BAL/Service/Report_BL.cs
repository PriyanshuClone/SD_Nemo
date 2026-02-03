using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Report_BL : IReport_BL
    {

        private readonly IReport_DL _Report_DL;
        private readonly IMapper _mapper;


        public Report_BL(IReport_DL Report_DL, IMapper mapper)
        {
            _Report_DL = Report_DL;
            _mapper = mapper;
        }




        public List<DepartmentReportDto> DepartmentReportList()
        {
            List<Department> Departmentfromdb = _Report_DL.DepartmentReportList();
            List<DepartmentReportDto> departmentReportDtos = _mapper.Map<List<DepartmentReportDto>>(Departmentfromdb);
            return departmentReportDtos;
        }

        public List<DesignationReportDto> DesignationReportList()
        {
            List<Designation> Designationfromdb = _Report_DL.DesignationReportList();
            List<DesignationReportDto> designationReportDtos = _mapper.Map<List<DesignationReportDto>>(Designationfromdb);
            return designationReportDtos;
        }

        public List<EmployeeReportDto> EmployeeReportList()
        {
            List<EmployeeBasicDetail> Designationfromdb = _Report_DL.EmployeeReportList();
            List<EmployeeReportDto> employeeReportDtos = _mapper.Map<List<EmployeeReportDto>>(Designationfromdb);
            return employeeReportDtos;
        }




        //public List<EmployeeBasicDetailReportDto> TableReportList()
        //{
        //    List<EmployeeBasicDetail> EmployeeBasicDetailsfromdb = _Report_DL.TableReportList();
        //    List<EmployeeBasicDetailReportDto> employeeBasicDetailReportDtos = _mapper.Map<List<EmployeeBasicDetailReportDto>>(EmployeeBasicDetailsfromdb);
        //    return employeeBasicDetailReportDtos;
        //}

        //public List<TableNameDto> GetTableNames()
        //{
        //    List<string> tableNamesFromDb = _Report_DL.GetTableNames();
        //    List<TableNameDto> tableNamesDto = tableNamesFromDb.Select(t => new TableNameDto { Payhead = t }).ToList();
        //    return tableNamesDto;
        //}



        public List<TableNameDto> TableReportList()
        {
            List<string> tableNamesFromDb = _Report_DL.TableReportList();
            List<TableNameDto> tableNameDtos = tableNamesFromDb.Select(name => new TableNameDto { TableName = name }).ToList();
            return tableNameDtos;
        }



        public async Task<Dictionary<string, List<string>>> GetAllTableColumnsAsync()
        {
            return await _Report_DL.GetAllTableColumnsAsync();
        }


        public async Task<Dictionary<string, List<string>>> GetParticularTableColumns(List<string> tableNames)
        {
            return await _Report_DL.GetParticularTableColumns(tableNames);
        }



        public async Task<IEnumerable<EmployeeDataReportDto>> EmployeeAllDataReport(List<Guid> employeeIds, List<Guid> departmentIds, List<Guid> designationIds)
        {
            var employeeReports = await _Report_DL.EmployeeAllDataReport(employeeIds, departmentIds, designationIds);
            return _mapper.Map<IEnumerable<EmployeeDataReportDto>>(employeeReports);
        }



        public async Task<List<SalaryReportFieldDto>> SalaryReportList(Guid branchId, string? month, string? salaryYear, Guid? departmentId, Guid? designationId)
        {
            // ULTRA-OPTIMIZATION: Manual EF Core Projection
            // This is the fastest way to retrieve data in EF Core.
            // 1. Only selects the specific columns required by the DTO.
            // 2. Bypasses AutoMapper reflection overhead.
            // 3. Generates the most efficient SQL execution plan.
            
            var query = _Report_DL.SalaryReportList(branchId, month, salaryYear, departmentId, designationId);

            // OPTIMIZED IMPLEMENTATION: Split Query + In-Memory Stitching
            // This bypasses EF Core's N+1 subquery issues with deep projections
            
            // 1. Fetch Main Data (Basic Joins only)
            var reportData = await query
                .Select(s => new SalaryReportFieldDto
                {
                    SalaryID = s.SalaryID,
                    UtilityFinancialYearId = s.UtilityFinancialYearId ?? Guid.Empty,
                    Month = s.Month,
                    SalaryYear = s.SalaryYear,
                    MonthlySalaryAmount = s.MonthlySalaryAmount,
                    MonthlySalaryDeduction = s.MonthlySalaryDeduction,
                    MonthlySalaryNetAmount = s.MonthlySalaryNetAmount,
                    EmployeeId = s.EmployeeId,
                    BranchId = s.BranchId,
                    EmployeeAttendanceId = s.EmployeeAttendanceId,
                    EmployeeBankDetailId = s.EmployeeBankDetailId ?? Guid.Empty,

                    // Basic Details (Excluding Statutory Collections)
                    EmployeeBasicDetail = s.EmployeeBasicDetail == null ? null : new EmployeeBasicDetailForSalaryReportDto
                    {
                        EmployeeId = s.EmployeeBasicDetail.EmployeeId,
                        EmployeeCode = s.EmployeeBasicDetail.EmployeeCode,
                        PayCode = s.EmployeeBasicDetail.PayCode,
                        GroupLeader = s.EmployeeBasicDetail.GroupLeader,
                        DesignationId = s.EmployeeBasicDetail.DesignationId,
                        DesignationName = s.EmployeeBasicDetail.Designation != null ? s.EmployeeBasicDetail.Designation.DesignationName : null,
                        DepartmentId = s.EmployeeBasicDetail.DepartmentId,
                        DepartmentName = s.EmployeeBasicDetail.Department != null ? s.EmployeeBasicDetail.Department.DepartmentName : null,
                        EmployeeFirstName = s.EmployeeBasicDetail.EmployeeFirstName,
                        EmployeeMiddleName = s.EmployeeBasicDetail.EmployeeMiddleName,
                        EmployeeLastName = s.EmployeeBasicDetail.EmployeeLastName,
                        DateOfJoining = s.EmployeeBasicDetail.DateOfJoining,
                        DateOfExit = s.EmployeeBasicDetail.DateOfExit,
                        PostedInCity = s.EmployeeBasicDetail.PostedInCity,
                        CompanyId = s.EmployeeBasicDetail.CompanyId,
                        CompanyName = s.EmployeeBasicDetail.Company != null ? s.EmployeeBasicDetail.Company.CompanyName : null,
                        CompanyBranchId = s.EmployeeBasicDetail.CompanyBranchId,
                        CompanyBranchName = s.EmployeeBasicDetail.CompanyBranch != null ? s.EmployeeBasicDetail.CompanyBranch.CompanyBranchName : null,
                        ManagerId = s.EmployeeBasicDetail.ManagerId,
                        ManagerName = s.EmployeeBasicDetail.Manager != null ? (s.EmployeeBasicDetail.Manager.EmployeeFirstName + " " + (s.EmployeeBasicDetail.Manager.EmployeeMiddleName ?? "") + " " + (s.EmployeeBasicDetail.Manager.EmployeeLastName ?? "")).Trim() : null,
                        MinimumWagesCategoryId = s.EmployeeBasicDetail.MinimumWagesCategoryId,
                        IsOnProbation = s.EmployeeBasicDetail.IsOnProbation,
                        Status = s.EmployeeBasicDetail.Status,
                        // Statutory fields populated in memory below
                        EmployeePfno = null,
                        EmployeeEsino = null,
                        EmployeeUanno = null,
                        EmployeePanno = null
                    },

                    // Attendance (1:1 Join)
                    EmployeeAttendance = s.EmployeeAttendance == null ? null : new EmployeeAttendanceSimpleDto
                    {
                        EmployeeAttendanceId = s.EmployeeAttendance.EmployeeAttendanceId,
                        EmployeeId = s.EmployeeAttendance.EmployeeId,
                        AttendanceMonth = s.EmployeeAttendance.AttendanceMonth,
                        AttendanceYear = s.EmployeeAttendance.AttendanceYear,
                        WorkingDays = s.EmployeeAttendance.WorkingDays,
                        PresentDays = s.EmployeeAttendance.PresentDays,
                        AbsentDays = s.EmployeeAttendance.AbsentDays,
                        Holidays = s.EmployeeAttendance.Holidays,
                        WeekOffDays = s.EmployeeAttendance.WeekOffDays,
                        CompOffDays = s.EmployeeAttendance.CompOffDays,
                        LeavesAvailed = s.EmployeeAttendance.LeavesAvailed,
                        ArrearDays = s.EmployeeAttendance.ArrearDays,
                        TotalDaysPayable = s.EmployeeAttendance.TotalDaysPayable,
                        NormalDayOvertime = s.EmployeeAttendance.NormalDayOvertime,
                        WeekOfDayOvetime = s.EmployeeAttendance.WeekOfDayOvetime,
                        Status = s.EmployeeAttendance.Status,
                        AttendanceSourceEntry = s.EmployeeAttendance.AttendanceSourceEntry
                    },

                    // Bank Detail (1:1 Join)
                    EmployeeBankDetail = s.EmployeeBankDetail == null ? null : new EmployeeBankDetailSimpleDto
                    {
                        Id = s.EmployeeBankDetail.Id,
                        EmployeeId = s.EmployeeBankDetail.EmployeeId,
                        BankMasterId = s.EmployeeBankDetail.BankMasterId,
                        BankName = s.EmployeeBankDetail.BankMaster != null ? s.EmployeeBankDetail.BankMaster.BankName : null,
                        AccountNumber = s.EmployeeBankDetail.AccountNumber,
                        Ifsccode = s.EmployeeBankDetail.Ifsccode,
                        MicrCode = s.EmployeeBankDetail.MicrCode,
                        AccountHolderName = s.EmployeeBankDetail.AccountHolderName,
                        BranchName = s.EmployeeBankDetail.BranchName,
                        BranchAddress = s.EmployeeBankDetail.BranchAddress,
                        Bank = s.EmployeeBankDetail.Bank,
                        AccountType = s.EmployeeBankDetail.AccountType,
                        IBANNumber = s.EmployeeBankDetail.IBANNumber,
                        Status = s.EmployeeBankDetail.Status,
                        PaymentType = s.EmployeeBankDetail.PaymentType,
                    },
                    
                    // Collections initialized empty
                    SalaryDetailFieldDtos = new List<SalaryDetailReportDto>(),
                    SalaryLoanRecoveryFieldDtos = new List<SalaryLoanRecoveryReportDto>(),
                    EmployeeleaveDetails = new List<EmployeeleaveDetailSimpleDto>()
                    
                }).ToListAsync();

            if (!reportData.Any()) return reportData;

            // 2. Fetch Bulk Data
            var salaryIds = reportData.Select(x => x.SalaryID).Distinct().ToList();
            var employeeIds = reportData.Select(x => x.EmployeeId.GetValueOrDefault()).Where(id => id != Guid.Empty).Distinct().ToList();

            // Execute sequentially to avoid DbContext threading issues (A second operation started...)
            var salaryDetails = await _Report_DL.GetSalaryDetailsInBulk(salaryIds);
            var recoveries = await _Report_DL.GetSalaryLoanRecoveriesInBulk(salaryIds);
            var leaves = await _Report_DL.GetEmployeeLeaveDetailsInBulk(employeeIds);
            var statutory = await _Report_DL.GetEmployeeStatutoryDetailsInBulk(employeeIds);
            var familyDetails = await _Report_DL.GetEmployeeFamilyDetailsInBulk(employeeIds);

            var salaryDetailsMap = salaryDetails.ToLookup(x => x.SalaryID);
            var recoveriesMap = recoveries.ToLookup(x => x.SalaryID);
            var leavesMap = leaves.ToLookup(x => x.EmployeeId);
            var statutoryMap = statutory.ToLookup(x => x.EmployeeId);
            var familyDetailsMap = familyDetails.ToLookup(x => x.EmployeeId);

            // 3. Stitch Data
            foreach (var dto in reportData)
            {
                // Salary Details
                if (salaryDetailsMap.Contains(dto.SalaryID))
                {
                    dto.SalaryDetailFieldDtos = salaryDetailsMap[dto.SalaryID]
                    .Where(sd => sd.PayHead != null && 
                                !(string.Equals(sd.PayHead.IsIncludeInCTC, "false", StringComparison.OrdinalIgnoreCase) || 
                                  string.Equals(sd.PayHead.IsIncludeInCTC, "no", StringComparison.OrdinalIgnoreCase)))
                    .Select(sd => new SalaryDetailReportDto
                    {
                        SalaryDetailId = sd.SalaryDetailId,
                        Amount = sd.Amount,
                        SalaryID = sd.SalaryID,
                        PayHeadId = sd.PayHeadId,
                        PayHead = sd.PayHead == null ? null : new PayHeadSimpleDto
                        {
                            PayHeadId = sd.PayHead.PayHeadId,
                            PayHeadName = sd.PayHead.PayHeadName,
                            PayHeadDisplayName = sd.PayHead.PayHeadDisplayName,
                            PayHeadFrequency = sd.PayHead.PayHeadFrequency,
                            PayHeadType = sd.PayHead.PayHeadType,
                            SerialNumber = sd.PayHead.SerialNumber,
                            PayHeadGroupName = sd.PayHead.PayHeadGroup != null ? sd.PayHead.PayHeadGroup.PayHeadGroupName : null
                        },
                        EmployeeCtcDetail = sd.EmployeeCtcDetail == null ? null : new EmployeeCtcDetailSimpleDto
                        {
                            EmployeeCtcDetailId = sd.EmployeeCtcDetail.EmployeeCtcDetailId,
                            EmployeeCtcId = sd.EmployeeCtcDetail.EmployeeCtcId,
                            PayHeadId = sd.EmployeeCtcDetail.PayHeadId,
                            Value = sd.EmployeeCtcDetail.Value,
                            Status = sd.EmployeeCtcDetail.Status
                        }
                    })
                    .OrderBy(sd => sd.PayHead?.PayHeadGroupName ?? "")
                    .ThenBy(sd => sd.PayHead?.SerialNumber ?? int.MaxValue)
                    .ToList();
                }

                // Recoveries
                if (recoveriesMap.Contains(dto.SalaryID))
                {
                    dto.SalaryLoanRecoveryFieldDtos = recoveriesMap[dto.SalaryID].Select(slr => new SalaryLoanRecoveryReportDto
                    {
                        SalaryLoanRecoveryId = slr.SalaryLoanRecoveryId,
                        SalaryID = slr.SalaryID,
                        EmployeeLoanRecoveryId = slr.EmployeeLoanRecoveryId,
                        EmployeeLoanRecovery = slr.EmployeeLoanRecovery == null ? null : new EmployeeLoanRecoverySimpleDto
                        {
                            EmployeeLoanRecoveryId = slr.EmployeeLoanRecovery.EmployeeLoanRecoveryId,
                            AmountRecovered = slr.EmployeeLoanRecovery.AmountRecovered,
                            DateOfReceipt = slr.EmployeeLoanRecovery.DateOfReceipt.ToString(),
                            ModeOfPayment = slr.EmployeeLoanRecovery.ModeOfPayment,
                            Remarks = slr.EmployeeLoanRecovery.Remarks
                        }
                    }).ToList();
                }

                if (dto.EmployeeBasicDetail != null)
                {
                    var empId = dto.EmployeeBasicDetail.EmployeeId;

                    // Leaves
                    if (leavesMap.Contains(empId))
                    {
                        dto.EmployeeleaveDetails = leavesMap[empId].Select(el => new EmployeeleaveDetailSimpleDto
                        {
                            EmployeeleaveDetailID = el.EmployeeleaveDetailID,
                            EmployeeId = el.EmployeeId,
                            LeaveTypeMasterId = el.LeaveTypeMasterId,
                            LeaveTypeName = el.LeaveTypeMaster != null ? el.LeaveTypeMaster.LeaveTypeName : null,
                            TotalEntitlement = el.TotalEntitlement,
                            TotalEcumulated = el.TotalEcumulated,
                            Availed = el.Availed,
                            TotalAvailable = el.TotalAvailable,
                            TotalApplied = el.TotalApplied
                        }).ToList();
                    }

                    // Statutory
                    var stat = statutoryMap[empId].FirstOrDefault();
                    if (stat != null)
                    {
                        dto.EmployeeBasicDetail.EmployeePfno = stat.EmployeePfno;
                        dto.EmployeeBasicDetail.EmployeeEsino = stat.EmployeeEsino;
                        dto.EmployeeBasicDetail.EmployeeUanno = stat.EmployeeUanno;
                        dto.EmployeeBasicDetail.EmployeePanno = stat.EmployeePanno;
                    }

                    // Family Details (Father and Husband)
                    if (familyDetailsMap.Contains(empId))
                    {
                        var empFamilyDetails = familyDetailsMap[empId].ToList();
                        
                        var father = empFamilyDetails.FirstOrDefault(fd => fd.MemberRelation == "Father");
                        if (father != null)
                        {
                            dto.EmployeeBasicDetail.FatherName = father.MemberName;
                            dto.EmployeeBasicDetail.FatherDateOfBirth = father.MemberDob;
                        }
                        
                        var husband = empFamilyDetails.FirstOrDefault(fd => fd.MemberRelation == "Husband");
                        if (husband != null)
                        {
                            dto.EmployeeBasicDetail.HusbandName = husband.MemberName;
                            dto.EmployeeBasicDetail.HusbandDateOfBirth = husband.MemberDob;
                        }
                    }
                }
            }

            return reportData;
        }

        public async Task<List<EmployeeWithRolesDto>> GetEmployeesWithRoles()
        {
            return await _Report_DL.GetEmployeesWithRoles();
        }


        public async Task<List<EmployeeContactDetailReportsDto>> EmployeeContactDetailReportAsync(
              Guid? companyId = null,
              Guid? branchId = null,
              Guid? departmentId = null,
              Guid? designationId = null,
               int? status = null, string? orderBy = null,
    string? groupBy = null)

        {
            var employeesQuery = _Report_DL.EmployeeContactdetailReport(
                companyId, branchId, departmentId, designationId, status, orderBy, groupBy);

            var employeeContactDetailReportDtos = await employeesQuery
                .Select(e => new EmployeeContactDetailReportsDto
                {
                    Id = e.EmployeeContactDetailsId,
                    WorkEmailId = e.Email,
                    PersonalEmailId = e.PersonalEmailId,
                    PrimaryMobileNo = e.PrimaryMobileNo,
                    SecondaryMobileNo = e.SecondaryMobileNo,
                    WorkPhoneNo = e.WorkPhoneNo,
                    ExtensionNo = e.ExtensionNo,
                    EmployeeId = e.EmployeeId,
                    Status = e.Status,
                    EmployeeCode = e.EmployeeBasicDetail.EmployeeCode,
                    EmployeeFirstName = e.EmployeeBasicDetail.EmployeeFirstName,
                    EmployeeLastName = e.EmployeeBasicDetail.EmployeeLastName
                })
                .ToListAsync(); 

            return employeeContactDetailReportDtos;
        }





        public async Task<List<EmployeeEducationDetailReportsDto>> EmployeeEducationDetailReportAsync(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null,
         Guid? designationId = null,
         int? status = null, string? orderBy = null,
     string? groupBy = null)
        {
            var educationQuery = _Report_DL.EmployeeEducationDetailReport(
                companyId, branchId, departmentId, designationId, status);

            if (!string.IsNullOrEmpty(groupBy))
            {
                switch (groupBy.ToLower())
                {
                    case "department":
                        educationQuery = educationQuery
                            .GroupBy(e => e.EmployeeBasicDetail.Department.DepartmentName)
                            .SelectMany(g =>
                                !string.IsNullOrEmpty(orderBy)
                                    ? ApplyEducationOrdering(g, orderBy)   
                                    : g.OrderBy(e => e.EmployeeBasicDetail.EmployeeFirstName));
                        break;

                    case "designation":
                        educationQuery = educationQuery
                            .GroupBy(e => e.EmployeeBasicDetail.Designation.DesignationName)
                            .SelectMany(g =>
                                !string.IsNullOrEmpty(orderBy)
                                    ? ApplyEducationOrdering(g, orderBy)
                                    : g.OrderBy(e => e.EmployeeBasicDetail.EmployeeFirstName));
                        break;
                }
            }
            else if (!string.IsNullOrEmpty(orderBy))
            {
                educationQuery = ApplyEducationOrdering(educationQuery, orderBy).AsQueryable(); 
            }



            var educationDetailReportDtos = await educationQuery
                .Select(e => new EmployeeEducationDetailReportsDto
                {
                    Id = e.EmployeeEducationDetailsId,
                    EmployeeQualification = e.EmployeeQualification,
                    EmployeeYearOfPassing = e.EmployeeYearOfPassing,
                    EmployeeBoardOrUniversity = e.EmployeeBoardOrUniversity,
                    EmployeePercentageSecured = e.EmployeePercentageSecured,
                    EmployeeCgpasecured = e.EmployeeCgpasecured,
                    EmployeeCertificateImage = e.EmployeeCertificateImage,
                    EmployeeMarksheetImage = e.EmployeeMarksheetImage,

                    EmployeeId = e.EmployeeId,
                    EmployeeCode = e.EmployeeBasicDetail.EmployeeCode,
                    EmployeeFirstName = e.EmployeeBasicDetail.EmployeeFirstName,
                    EmployeeLastName = e.EmployeeBasicDetail.EmployeeLastName,
                    
                    DepartmentName = e.EmployeeBasicDetail.Department.DepartmentName,
                    DesignationName = e.EmployeeBasicDetail.Designation.DesignationName,

                    Status = e.Status
                })
                .ToListAsync();

            return educationDetailReportDtos;
        }



        private IEnumerable<EmployeeEducationDetail> ApplyEducationOrdering(IEnumerable<EmployeeEducationDetail> query, string orderBy)
        {
            switch (orderBy.ToLower())
            {
                case "department":
                    return query.OrderBy(e => e.EmployeeBasicDetail.Department.DepartmentName);
                case "designation":
                    return query.OrderBy(e => e.EmployeeBasicDetail.Designation.DesignationName);
                case "employeename":
                    return query.OrderBy(e => e.EmployeeBasicDetail.EmployeeFirstName + " " + e.EmployeeBasicDetail.EmployeeLastName);
                default:
                    return query.OrderBy(e => e.EmployeeBasicDetail.EmployeeFirstName);
            }
        }


        //public List<EmployeeNomineeReportDto> EmployeeNomnieDetailReport()
        //{
        //    List<EmployeeNominee> Emplpoyeefromdb = _Report_DL.EmployeeNomnieDetailReport();
        //    List<EmployeeNomineeReportDto> employeeNomineeReportDtos = _mapper.Map<List<EmployeeNomineeReportDto>>(Emplpoyeefromdb);
        //    return employeeNomineeReportDtos;
        //}

        //public List<EmployeeNomineeReportsDto> EmployeenomineeDetailReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null)

        //{
        //    var nomineeFromDb = _Report_DL.EmployeeNomineeDetailReport(
        //         companyId, branchId, departmentId, designationId, status
        //    );

        //    var nomineeReportDtos = nomineeFromDb.Select(n => new EmployeeNomineeReportsDto
        //    {
        //        EmployeeNomineeId = n.EmployeeNomineeId,
        //        NomineePercentOfShare = n.NomineePercentOfShare,
        //        EmployeeFamilyId = n.EmployeeFamilyId,
        //        EmployeeNomineeTypeId = n.EmployeeNomineeTypeId,
        //        EmployeeId = n.EmployeeId,
        //        EmployeeCode = n.EmployeeBasicDetail?.EmployeeCode,
        //        EmployeeFirstName = n.EmployeeBasicDetail?.EmployeeFirstName,
        //        EmployeeLastName = n.EmployeeBasicDetail?.EmployeeLastName
        //    }).ToListAsync();

        //    return nomineeReportDtos;
        //}

        public async Task<List<EmployeeNomineeReportsDto>> EmployeeNomineeDetailReportAsync( Guid? companyId = null,Guid? branchId = null,Guid? departmentId = null,Guid? designationId = null,
         int? status = null)
        {
            var nomineeQuery = _Report_DL.EmployeeNomineeDetailReport(companyId, branchId, departmentId, designationId, status);

            var nomineeReportDtos = await nomineeQuery
                .Select(n => new EmployeeNomineeReportsDto
                {
                    EmployeeNomineeId = n.EmployeeNomineeId,
                    NomineePercentOfShare = n.NomineePercentOfShare,
                    EmployeeFamilyId = n.EmployeeFamilyId,
                    EmployeeNomineeTypeId = n.EmployeeNomineeTypeId,
                    NomineeType = n.EmployeeNomineeType.NomineeType,
                    EmployeeId = n.EmployeeId,
                    EmployeeCode = n.EmployeeBasicDetail.EmployeeCode,
                    EmployeeFirstName = n.EmployeeBasicDetail.EmployeeFirstName,
                    EmployeeLastName = n.EmployeeBasicDetail.EmployeeLastName,
                    MemberName = n.EmployeeFamilyDetail.MemberName,
                    MemberRelation = n.EmployeeFamilyDetail.MemberRelation,
                    MemberDob = n.EmployeeFamilyDetail.MemberDob

                })
                .ToListAsync();

            return nomineeReportDtos;
        }




        //public List<EmployeeFamilyContactDetailReportDto> EmployeeFamilyDetailReport()
        //{
        //    List<EmployeeFamilyDetail> Emplpoyeefromdb = _Report_DL.EmployeeFamilyDetailReport();
        //    List<EmployeeFamilyContactDetailReportDto> employeeFamilyContactDetailReportDtos = _mapper.Map<List<EmployeeFamilyContactDetailReportDto>>(Emplpoyeefromdb);
        //    return employeeFamilyContactDetailReportDtos;
        //}


        //   public List<EmployeeFamilyContactDetailReportsDto> EmployeeFamilyContactReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null)

        //    {
        //        var familyFromDb = _Report_DL.EmployeeFamilyDetailReport(companyId, branchId, departmentId, designationId, status);

        //        var familyReportDtos = familyFromDb.Select(f => new EmployeeFamilyContactDetailReportsDto
        //        {
        //            EmployeeFamilyId = f.EmployeeFamilyId,
        //            MemberName = f.MemberName,
        //            MemberRelation = f.MemberRelation,
        //            EmployeeId = f.EmployeeId,
        //            EmployeeCode = f.EmployeeBasicDetail?.EmployeeCode,
        //            EmployeeFirstName = f.EmployeeBasicDetail?.EmployeeFirstName,
        //            EmployeeLastName = f.EmployeeBasicDetail?.EmployeeLastName,
        //            Status = f.Status,

        //            EmployeeContactDetailsFamilyDtos = f.EmployeeContactDetailsFamilies?.Select(c => new EmployeeContactDetailsFamilyDto
        //            {

        //               Id = c.Id,
        //                PersonalEmailId = c.PersonalEmailId,
        //                PrimaryMobileNo = c.PrimaryMobileNo,
        //                SecondaryMobileNo = c.SecondaryMobileNo,
        //                 WorkPhoneNo = c.WorkPhoneNo,
        //                 EmergencyContactNumber = c.EmergencyContactNumber,
        //                  Remark = c.Remark,
        //}).ToList() ?? new List<EmployeeContactDetailsFamilyDto>()
        //        }).ToList();

        //        return familyReportDtos;
        //    }


        public async Task<List<EmployeeFamilyContactDetailReportsDto>> EmployeeFamilyContactReportAsync(
    Guid? companyId = null,
    Guid? branchId = null,
    Guid? departmentId = null,
    Guid? designationId = null,
    int? status = null)
        {
            var query = _Report_DL.EmployeeFamilyDetailReport(companyId, branchId, departmentId, designationId, status);

            var result = await query
                .Select(f => new EmployeeFamilyContactDetailReportsDto
                {
                    EmployeeFamilyId = f.EmployeeFamilyId,
                    MemberName = f.MemberName,
                    MemberRelation = f.MemberRelation,
                    EmployeeId = f.EmployeeId,
                    EmployeeCode = f.EmployeeBasicDetail.EmployeeCode,
                    EmployeeFirstName = f.EmployeeBasicDetail.EmployeeFirstName,
                    EmployeeLastName = f.EmployeeBasicDetail.EmployeeLastName,
                    Status = f.Status,
                    EmployeeContactDetailsFamilyDtos = f.EmployeeContactDetailsFamilies
                        .Select(c => new EmployeeContactDetailsFamilyDto
                        {
                            Id = c.Id,
                            PersonalEmailId = c.PersonalEmailId,
                            PrimaryMobileNo = c.PrimaryMobileNo,
                            SecondaryMobileNo = c.SecondaryMobileNo,
                            WorkPhoneNo = c.WorkPhoneNo,
                            EmergencyContactNumber = c.EmergencyContactNumber,
                            Remark = c.Remark
                        }).ToList()
                })
                .ToListAsync();

            return result;
        }


        public async Task<List<SalaryReportFieldDto>> EpfReport(string? EstablishmentID, string AttendanceMonth)
        {
            var employeeDetailsFromDb = await _Report_DL.EpfReport(EstablishmentID, AttendanceMonth);
            var salaryEmployeeDetailsFieldDtos = _mapper.Map<List<SalaryReportFieldDto>>(employeeDetailsFromDb);
            return salaryEmployeeDetailsFieldDtos;
        }

        public async Task<List<Employeeform11DetailsDto>> GetForm11ReportsDetailsAsync(Guid branchId, string month)
        {
            var employees = await _Report_DL.GetForm11ReportsDetailsAsync(branchId, month);

            if (employees == null || !employees.Any())
            {
                throw new Exception("No Records found");
            }

            var employeeDetailsDTO = new List<Employeeform11DetailsDto>();

            foreach (var employee in employees)
            {
                var pfPreviousDetail = employee.PfPreviousEmployeeDetails?.FirstOrDefault();
                var educationDetail = employee.EmployeeEducationDetails?.FirstOrDefault();

                var dto = new Employeeform11DetailsDto
                {
                    EmployeeId = employee.EmployeeId,
                    EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeMiddleName} {employee.EmployeeLastName}",
                    FamilyDetails = employee.EmployeeFamilyDetails
                        .Select(f => new FamilyMemberDTO
                        {
                            MemberName = f.MemberName,
                            Relation = f.MemberRelation
                        }).ToList(),
                    DateOfJoining = employee.DateOfJoining ?? null,
                    DateOfBirth = employee.EmployeePersonalDetails.FirstOrDefault()?.EmployeeDob ?? "N/A",
                    Gender = employee.EmployeePersonalDetails.FirstOrDefault()?.GenderId ?? "Not Specified",
                    MaritalStatus = employee.EmployeePersonalDetails.FirstOrDefault()?.MaritalStatus ?? "Not Specified",
                    Email = employee.EmployeeContactDetails.FirstOrDefault()?.PersonalEmailId ?? "Not Provided",
                    MobileNumber = employee.EmployeeContactDetails.FirstOrDefault()?.PrimaryMobileNo ?? "Not Provided",
                    PanNumber = employee.EmployeeStatutoryIdentityNo.FirstOrDefault()?.EmployeePanno ?? "Not Provided",
                    PFNumber = employee.EmployeeStatutoryIdentityNo.FirstOrDefault()?.EmployeePfno ?? "Not Provided",
                    UANNumber = employee.EmployeeStatutoryIdentityNo.FirstOrDefault()?.EmployeeUanno ?? "Not Provided",
                    BankAccountNumber = employee.EmployeeBankDetails.FirstOrDefault()?.AccountNumber ?? "Not Provided",
                    IFSCCode = employee.EmployeeBankDetails.FirstOrDefault()?.Ifsccode ?? "Not Provided",
                    BranchName = employee.CompanyBranch?.CompanyBranchName ?? "Branch Not Available",
                    BranchId = branchId,
                    Month = month,
                    PfPreviousEmployeeDetailId = pfPreviousDetail?.PfPreviousEmployeeDetailId ?? Guid.Empty,
                    CompanyName = pfPreviousDetail?.CompanyName ?? "Not Provided",
                    PreviousEmployerUAN = pfPreviousDetail?.UANnumber ?? "Not Provided",
                    PreviousEmployerJoiningDate = pfPreviousDetail?.DateOfJoining,
                    PreviousEmployerExitDate = pfPreviousDetail?.DateOfExit,
                    EPFApplicable = pfPreviousDetail?.IsEPFapplicable,
                    EmployeeEducationDetailsId = educationDetail?.EmployeeEducationDetailsId ?? Guid.Empty,
                    EmployeeQualification = educationDetail?.EmployeeQualification ?? "Not Provided",
                    EmployeeYearOfPassing = educationDetail?.EmployeeYearOfPassing,
                    EmployeeBoardOrUniversity = educationDetail?.EmployeeBoardOrUniversity ?? "Not Provided",
                    EmployeePercentageSecured = educationDetail?.EmployeePercentageSecured ?? 0,
                    EmployeeCgpasecured = educationDetail?.EmployeeCgpasecured ?? 0,
                    EmployeeCertificateImage = educationDetail?.EmployeeCertificateImage ?? "No Image Available",
                    EmployeeMarksheetImage = educationDetail?.EmployeeMarksheetImage ?? "No Image Available",

                };

                employeeDetailsDTO.Add(dto);
            }

            return employeeDetailsDTO;
        }

        public async Task<Form3AReportDto> GetForm3AReportsdetailasync(Guid EmployeeId)
        {
            var actionName = nameof(GetForm3AReportsdetailasync);

            try
            {
                var employee = await _Report_DL.GetForm3AReportsdetailasync(EmployeeId);
                if (employee == null)
                {
                    throw new Exception("No Record found");
                }

                var salary = employee.Salaries.FirstOrDefault();
                var form3AReportDto = new Form3AReportDto
                {
                    EmployeeId = employee.EmployeeId,
                    EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeMiddleName} {employee.EmployeeLastName}",
                    PFNumber = employee.EmployeeStatutoryIdentityNo.FirstOrDefault()?.EmployeePfno ?? "Not Provided",
                    UANNumber = employee.EmployeeStatutoryIdentityNo.FirstOrDefault()?.EmployeeUanno ?? "Not Provided",
                    CompanyBranchName = employee.CompanyBranch?.CompanyBranchName ?? "Branch Not Available",
                    CompanyBranchId = employee.CompanyBranchId,
                    SalaryMonth = salary?.Month ?? "Not Available",
                    TotalSalaryAmount = salary?.SalaryDetails.Sum(sd => sd.Amount) ?? 0,
                };
                form3AReportDto.FamilyDetails = new List<FamilyMembersDTO>();
                foreach (var family in employee.EmployeeFamilyDetails)
                {
                    form3AReportDto.FamilyDetails.Add(new FamilyMembersDTO
                    {
                        MemberName = family.MemberName,
                        Relation = family.MemberRelation
                    });
                }

                form3AReportDto.SalaryDetails = new List<SalaryDetailDTO>();
                if (salary != null)
                {
                    foreach (var sd in salary.SalaryDetails)
                    {
                        var salaryDetailDto = new SalaryDetailDTO
                        {
                            SalaryDetailId = sd.SalaryDetailId,
                            Amount = sd.Amount,
                            PayHeadId = sd.PayHeadId,
                            PayHeadName = sd.PayHead.PayHeadName,
                            PayHeadDisplayName = sd.PayHead.PayHeadDisplayName,
                            PayHeadFrequency = sd.PayHead.PayHeadFrequency,
                            PayHeadType = sd.PayHead.PayHeadType,
                            EligibilityMaxSalaryLimit = sd.PayHead.EligibilityMaxSalaryLimit,
                            EligibilityMinSalaryLimit = sd.PayHead.EligibilityMinSalaryLimit,
                            MinSalaryAmt = sd.PayHead.MinSalaryAmt,
                            MaxSalaryAmt = sd.PayHead.MaxSalaryAmt,
                            PayHeadMaxAmount = sd.PayHead.PayHeadMaxAmount,
                            IsIncludeInCTC = sd.PayHead.IsIncludeInCTC,
                            IsOverrideAtCompanyLevel = sd.PayHead.IsOverrideAtCompanyLevel,
                            PayHeadMaxSalaryAmountAsPerCompany = sd.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                            IsOverrideAtEmployeeLevel = sd.PayHead.IsOverrideAtEmployeeLevel,
                            PayHeadMaxSalaryAmountEmployee = sd.PayHead.PayHeadMaxSalaryAmountEmployee,
                            PayHeadDetails = new List<PayHeadDetailDTO>()
                        };

                        foreach (var phd in sd.PayHead.PayHeadDetails)
                        {
                            salaryDetailDto.PayHeadDetails.Add(new PayHeadDetailDTO
                            {
                                PayHeadDetailId = phd.PayHeadDetailId,
                                CalculationType = phd.CalculationType,
                                PayHeadValue = phd.PayHeadValue
                            });
                        }

                        form3AReportDto.SalaryDetails.Add(salaryDetailDto);
                    }
                }
                return form3AReportDto;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public List<ReimbursementRequestFieldDto> ReimbursementRequestListByType(Guid type, DateTime startDate, DateTime endDate)
        {
            List<ReimbursementRequest> EmployeeReimbursementfromdb = _Report_DL.ReimbursementRequestListByType(type, startDate, endDate);
            List<ReimbursementRequestFieldDto> reimbursementRequestDtos = _mapper.Map<List<ReimbursementRequestFieldDto>>(EmployeeReimbursementfromdb);
            return reimbursementRequestDtos;
        }

        public List<ReimbursementRequestFieldDto> ReimbursementRequestListByType(string type, DateTime startDate, DateTime endDate)
        {
            List<ReimbursementRequest> EmployeeReimbursementfromdb = _Report_DL.ReimbursementRequestListByType(type, startDate, endDate);
            List<ReimbursementRequestFieldDto> reimbursementRequestDtos = _mapper.Map<List<ReimbursementRequestFieldDto>>(EmployeeReimbursementfromdb);
            return reimbursementRequestDtos;
        }



        public async Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null)
        {

            var data = await _Report_DL.GetEmployeeExtensionReportAsync(
                companyId, branchId, departmentId, designationId, status);

            return data;
        }


        //public async Task<List<EmployeeExtensionReport>> GetMenPowerReport()
        //{
        //    return await _Report_DL.GetMenPowerReportAsync();
        //}

        public async Task<object> GetMenPowerReport(
    string? branchName = null,
    string? departmentName = null,
    string? designationName = null,
    int? month = null,
    int? year = null,
    string? status = null)

        {
            var result = await _Report_DL.GetMenPowerReportAsync(branchName, departmentName, designationName, month, year, status);

            if (result == null || !result.Any())
                return new SimpleResponseDto { Message = "No Any Record under this Criteria", IsSuccess = false };

            return result;
        }

        public async Task<List<PFAndESIReport>> GetEmployeePFReport()
        {
            return await _Report_DL.GetEmployeePFReport();
        }

        public async Task<List<PFAndESIReport>> GetESIReport()
        {
            return await _Report_DL.GetESIReport();
        }

        /// <summary>
        /// Business Logic: Gets distinct month and year combinations from Employee PF Report data
        /// This method calls the data layer to retrieve distinct month and year values from PF report
        /// </summary>
        /// <returns>List of distinct month and year DTOs</returns>
        public async Task<List<MonthYearDTO>> GetEmployeePFReportDistinctMonthYear()
        {
            return await _Report_DL.GetEmployeePFReportDistinctMonthYear();
        }

        /// <summary>
        /// Business Logic: Gets distinct month and year combinations from ESI Report data
        /// This method calls the data layer to retrieve distinct month and year values from ESI report
        /// </summary>
        /// <returns>List of distinct month and year DTOs</returns>
        public async Task<List<MonthYearDTO>> GetESIReportDistinctMonthYear()
        {
            return await _Report_DL.GetESIReportDistinctMonthYear();
        }

        public async Task<List<SalarySummaryDTO>> GetSalarySummaries()
        {
            return await _Report_DL.GetSalarySummaries();
        }


        public async Task<List<SalarybranchDto>> GetSalaryDetail(Guid? companyBranchId = null)
        {
            return await _Report_DL.GetSalaryDetail(companyBranchId);
        }

        public async Task<List<EmployeeLoanReportDto>> GetEmployeeLoanReportAsync(Guid? branchId = null, int? month = null, int? year = null)
        {
            return await _Report_DL.GetEmployeeLoanReportAsync(branchId, month, year);
        }


        public async Task<IncrementLetterDto> GetIncrementLetterAsync(Guid employeeId, string financialYear)
        {
            return await _Report_DL.GetIncrementLetterAsync(employeeId, financialYear);
        }


        public async Task<List<IncrementLetterDto>> GetAllIncrementLettersAsync()
        {
            return await _Report_DL.GetAllIncrementLettersAsync();
        }




        public async Task<List<SalaryComponentDto>> GetSalaryComponentByEmployeeIdAsync(Guid employeeId)
        {
            return await _Report_DL.GetSalaryComponentByEmployeeIdAsync(employeeId);
        }


        public async Task<List<SalaryComponentDto>> GetAllEmployeesSalaryComponentsAsync()
        {
            return await _Report_DL.GetAllEmployeesSalaryComponentsAsync();
        }


        public async Task AddDaAndCommissionAsync(SalaryComponentPostDto dto)
        {
            await _Report_DL.AddDaAndCommissionAsync(dto);
        }

        public async Task<GratuityPostDto> AddGratuityAsync(GratuityPostDto gratuityDto)
        {
            var gratuityEntity = _mapper.Map<Gratuity>(gratuityDto);

            var result = await _Report_DL.AddGratuityAsync(gratuityEntity);

            var resultDto = _mapper.Map<GratuityPostDto>(result);

            return resultDto;
        }


        public async Task<List<GratuityGetDto>> GetAllGratuitiesAsync()
        {
            return await _Report_DL.GetAllGratuitiesAsync();
        }


        public async Task<List<GratuityGetDto>> GetGratuitiesByEmployeeIdAsync(Guid employeeId)
        {
            return await _Report_DL.GetGratuitiesByEmployeeIdAsync(employeeId);
        }

      

       public async Task<GratuityRuleDto> AddGratuityAsync(GratuityRuleDto gratuityDto)
        {
            var gratuityEntity = _mapper.Map<GratuityRule>(gratuityDto);

            var result = await _Report_DL.AddGratuityRules(gratuityEntity);

            var resultDto = _mapper.Map<GratuityRuleDto>(result);

            return resultDto;
        }



        public async Task<GratuityRuleDto> GetAttendenceByIdAsync(Guid id)
        {
            var rule = await _Report_DL.GetGratuityRuleByIdAsync(id);
            if (rule == null)
            {
                return null;
            }
            return _mapper.Map<GratuityRuleDto>(rule);
        }


        public async Task UpdateAttendenceAsync(Guid id, GratuityRuleDto gratuityRuleDto)
        {
            var GratuityRule = await _Report_DL.GetGratuityRuleByIdAsync(id);
            if (GratuityRule == null)
            {
                return;
            }
            _mapper.Map(gratuityRuleDto, GratuityRule);

            await _Report_DL.UpdateAttendenceAsync(GratuityRule);
        }


        public List<GratuityRuleDto> GratuityRuleList()
        {
            List<GratuityRule> GratuityRulefromdb = _Report_DL.GetAllGraruitiesRules();
            List<GratuityRuleDto> gratuityRuleDtos = _mapper.Map<List<GratuityRuleDto>>(GratuityRulefromdb);
            return gratuityRuleDtos;
        }


        public async Task<List<EmployeePersonalDetailFieldDto>> EmployeeBasicDetailAndPersonalListFiltered(
              Guid? branchId, Guid? departmentId, Guid? designationId, int? status, string? orderBy, string? groupBy)
        {
            // 1. Fetch Core Data (Basic Joins only)
            var employeePersonalFromDb = await _Report_DL.EmployeeBasicDetailAndPersonalListFiltered(branchId, departmentId, designationId, status, orderBy, groupBy);

            if (employeePersonalFromDb == null || !employeePersonalFromDb.Any())
                return new List<EmployeePersonalDetailFieldDto>();

            // 2. Fetch Bulk Data for collections sequentially to avoid DB context threading issues
            var employeeIds = employeePersonalFromDb.Select(x => x.EmployeeId).Distinct().ToList();

            var bankDetails = await _Report_DL.GetEmployeeBankDetailsInBulk(employeeIds);
            var addressDetails = await _Report_DL.GetEmployeeAddressDetailsInBulk(employeeIds);
            var contactDetails = await _Report_DL.GetEmployeeContactDetailsInBulk(employeeIds);
            var statutoryDetails = await _Report_DL.GetEmployeeStatutoryDetailsInBulk(employeeIds);
            var identificationProofs = await _Report_DL.GetEmployeeIdentificationProofsInBulk(employeeIds);

            // Create Lookup Maps for O(1) access
            var bankMap = bankDetails.ToLookup(x => x.EmployeeId);
            var addressMap = addressDetails.ToLookup(x => x.EmployeeId);
            var contactMap = contactDetails.ToLookup(x => x.EmployeeId);
            var statutoryMap = statutoryDetails.ToLookup(x => x.EmployeeId);
            var identityMap = identificationProofs.ToLookup(x => x.EmployeeId);

            // 3. Map the main result set in bulk (much faster than individual calls in a loop)
            var resultDtos = _mapper.Map<List<EmployeePersonalDetailFieldDto>>(employeePersonalFromDb);

            // Zip them together so we have both DTO and original entity (for ID access) in the loop
            var pairedData = resultDtos.Zip(employeePersonalFromDb, (dto, entity) => new { Dto = dto, Entity = entity }).ToList();

            // 4. Stitch Collections and Computed Fields (Parallel for CPU efficiency during decryption and sub-mapping)
            Parallel.ForEach(pairedData, pair =>
            {
                var dto = pair.Dto;
                var personal = pair.Entity;
                var empId = personal.EmployeeId;

                if (dto.EmployeeBasicDetail != null)
                {
                    // Stitch Collections
                    var banks = bankMap[empId];
                    if (banks.Any())
                        dto.EmployeeBasicDetail.EmployeeBankDetails = _mapper.Map<List<EmployeeBankDetailSimpleDto>>(banks.ToList());

                    var addresses = addressMap[empId];
                    if (addresses.Any())
                        dto.EmployeeBasicDetail.AddressDetails = _mapper.Map<List<AddressDetailSimpleDto>>(addresses.ToList());

                    var contacts = contactMap[empId];
                    if (contacts.Any())
                        dto.EmployeeBasicDetail.EmployeeContactDetails = _mapper.Map<List<EmployeeContactDetailSimpleDto>>(contacts.ToList());

                    var statutoryList = statutoryMap[empId];
                    if (statutoryList.Any())
                        dto.EmployeeBasicDetail.EmployeeStatutoryIdentityNos = _mapper.Map<List<EmployeeStatutoryIdentityNoSimpleDto>>(statutoryList.ToList());

                    // Stitch Summary/Computed Fields
                    var identity = identityMap[empId].FirstOrDefault();
                    if (identity != null && !string.IsNullOrEmpty(identity.EmployeeIdentificationNo))
                    {
                        try
                        {
                            dto.EmployeeBasicDetail.AadharNo = EncryptDecryptManager.Decrypt(identity.EmployeeIdentificationNo);
                        }
                        catch { /* Skip decryption if it fails */ }
                    }

                    var statutory = statutoryList.FirstOrDefault();
                    if (statutory != null)
                    {
                        dto.EmployeeBasicDetail.PanNo = statutory.EmployeePanno;
                    }

                    var primaryAddress = addresses.FirstOrDefault();
                    if (primaryAddress != null)
                    {
                        dto.EmployeeBasicDetail.AddressLine = primaryAddress.AddressLine;
                        dto.EmployeeBasicDetail.CityName = primaryAddress.City?.LocationName;
                        dto.EmployeeBasicDetail.StateName = primaryAddress.State?.LocationName;
                        dto.EmployeeBasicDetail.CountryName = primaryAddress.Country?.LocationName;
                    }
                }
            });

            return resultDtos;
        }




    }
}
