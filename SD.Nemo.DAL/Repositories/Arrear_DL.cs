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
    public class Arrear_DL : IArrear_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Arrear_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public async Task<ArrearMaster> CreateArrearMaster(ArrearMaster arrearMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(arrearMaster);
            _SD_NemoDbContext.SaveChanges();
            return arrearMaster;
        }

        public List<ArrearMaster> ArrearMasterList()
        {
            var result = _SD_NemoDbContext;
            return result.ArrearMasters.ToList();
        }

        public async Task<ArrearMaster> ArrearMasterById(Guid ArrearMasterId)
        {

            var arrearMaster= await _SD_NemoDbContext.ArrearMasters.FindAsync(ArrearMasterId);

            return arrearMaster;

        }





        public async Task<ArrearMaster> ArrearMasterUpdate(ArrearMaster arrearMaster)
        {
            _SD_NemoDbContext.Entry(arrearMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return arrearMaster;
        }

        public async Task<bool> DeleteArrearMaster(Guid ArrearMasterId)
        {
            var Arrear = await _SD_NemoDbContext.ArrearMasters.FirstOrDefaultAsync(x => x.ArrearMasterId == ArrearMasterId);
            var result = _SD_NemoDbContext.ArrearMasters.Remove(Arrear);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        public async Task<List<EmployeeCtc>> GetFilteredEmployeeCtcs(DateTime fromDate, DateTime toDate)
        {
           
            var ctcList = await _SD_NemoDbContext.EmployeeCtcs
                .Include(E =>E.EmployeeBasicDetail).ThenInclude(D =>D.Department)
    .           Where(ctc => ctc.CreatedDate >= fromDate && ctc.CreatedDate <= toDate)
               .Where(ctc => Microsoft.EntityFrameworkCore.SqlServerDbFunctionsExtensions.DateDiffMonth(
                    EF.Functions,
                    ctc.EffectiveDate,
                    ctc.CreatedDate) > 0)
                .Where(ctc => ctc.Status == 1) 
               .ToListAsync();


            return ctcList;
        }



        public async Task<List<EmployeeDataResponseDto>> GetEmployeeFullDetails(List<EmployeeRequestDto> employeeRequests)
        {
            var responseList = new List<EmployeeDataResponseDto>();

            foreach (var request in employeeRequests)
            {
                var employeeId = request.EmployeeId;

                // 1. Get All CTCs (Active & Inactive)
                var ctcs = await _SD_NemoDbContext.EmployeeCtcs
                    .Where(c => c.EmployeeId == employeeId)
                    .Select(c => new EmployeeCtc
                    {
                        EmployeeCtcId = c.EmployeeCtcId,
                        CtcAmount = c.CtcAmount,
                        MonthlyCtcAmount = c.MonthlyCtcAmount,
                        EffectiveDate = c.EffectiveDate,
                        PayHeadTemplateId = c.PayHeadTemplateId,
                        Status = c.Status,
                        EmployeeBasicDetail = new EmployeeBasicDetail
                        {
                            EmployeeId = c.EmployeeBasicDetail.EmployeeId,
                            EmployeeCode = c.EmployeeBasicDetail.EmployeeCode,
                            PayCode = c.EmployeeBasicDetail.PayCode,
                            EmployeeFirstName = c.EmployeeBasicDetail.EmployeeFirstName,
                            EmployeeMiddleName = c.EmployeeBasicDetail.EmployeeMiddleName,
                            EmployeeLastName = c.EmployeeBasicDetail.EmployeeLastName,
                            DateOfJoining = c.EmployeeBasicDetail.DateOfJoining,
                            GroupLeader = c.EmployeeBasicDetail.GroupLeader,


                        },
                        EmployeeCtcDetails = c.EmployeeCtcDetails.Select(ctcDetail => new EmployeeCtcDetail
                        {
                            EmployeeCtcDetailId = ctcDetail.EmployeeCtcDetailId,
                            Value = ctcDetail.Value,
                            Status = ctcDetail.Status,
                            PayHeadId = ctcDetail.PayHeadId,
                            PayHead = new PayHead
                            {
                                PayHeadId = ctcDetail.PayHead.PayHeadId,
                                SerialNumber = ctcDetail.PayHead.SerialNumber,
                                PayHeadName = ctcDetail.PayHead.PayHeadName,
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
                    })
                    .ToListAsync();

                // 2. Get Attendance for All Provided Months
                var attendanceQuery = _SD_NemoDbContext.EmployeeAttendances
                    .Where(a => a.EmployeeId == employeeId);

                var attendanceList = new List<EmployeeAttendance>();
                foreach (var monthDate in request.MonthStartDates)
                {

                    var monthName = monthDate.ToString("MMMM"); // Example: "July"
                    var yearString = monthDate.Year.ToString(); // Example: "2025"

                    var attendance = await attendanceQuery
                        .Where(a => a.AttendanceMonth == monthName && a.AttendanceYear == yearString)
                        .Select(a => new EmployeeAttendance
                        {
                            EmployeeAttendanceId = a.EmployeeAttendanceId,
                            AttendanceMonth = a.AttendanceMonth,
                            AttendanceYear = a.AttendanceYear,
                            PresentDays = a.PresentDays,
                            AbsentDays = a.AbsentDays,
                            TotalDaysPayable = a.TotalDaysPayable
                        })
                        .FirstOrDefaultAsync();

                    if (attendance != null)
                        attendanceList.Add(attendance);
                }

                // 3. Get Salaries for All Provided Months
                var salaryQuery = _SD_NemoDbContext.Salaries
                    .Where(s => s.EmployeeId == employeeId);

                var salaryList = new List<Salary>();
                foreach (var monthDate in request.MonthStartDates)
                {
                    var monthName = monthDate.ToString("MMMM"); // Example: "July"
                    var yearString = monthDate.Year.ToString(); // Example: "2025"

                    var salary = await salaryQuery
                        .Where(s => s.Month == monthName && s.SalaryYear == yearString)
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

                        })
                        .FirstOrDefaultAsync();

                    if (salary != null)
                    {
                        var salaryDetails = await _SD_NemoDbContext.SalaryDetails
                            .Where(sd => sd.SalaryID == salary.SalaryID)
                            .Select(sd => new SalaryDetail
                            {
                                SalaryDetailId = sd.SalaryDetailId,
                                Amount = sd.Amount,
                                PayHeadId = sd.PayHeadId
                            })
                            .ToListAsync();

                        salary.SalaryDetails = salaryDetails;
                        salaryList.Add(salary);
                    }
                }

                responseList.Add(new EmployeeDataResponseDto
                {
                    EmployeeId = employeeId,
                    EmployeeCtcs = ctcs,
                    Attendances = attendanceList,
                    Salaries = salaryList
                });
            }

            return responseList;
        }




        public async Task AddBulkEmployeeArrearsAsync(List<EmployeeArrear> employeeArrears)
        {
            await _SD_NemoDbContext.EmployeeArrears.AddRangeAsync(employeeArrears);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task<List<EmployeeArrear>> GetEmployeeArrearsAsync(
     Guid? branchId,
     Guid? departmentId,
     Guid? designationId,
     Guid? financialYearId,
     Guid? arrearMasterId,
     DateTime? fromDate,
     DateTime? toDate)
        {
            var query = _SD_NemoDbContext.EmployeeArrears
                .AsNoTracking()
                .Include(e => e.EmployeeBasicDetail).ThenInclude(e => e.Department)
                .Include(e => e.EmployeeBasicDetail).ThenInclude(e => e.Designation)
                .Include(e => e.CompanyBranch)
                .Include(e => e.ArrearMaster)
                .Include(e => e.EmployeeAttendance)
                .Include(e => e.EmployeeArrearDetails).ThenInclude(d => d.PayHead)
                .AsQueryable();

            if (branchId.HasValue && branchId != Guid.Empty)
                query = query.Where(e => e.CompanyBranchId == branchId);

            if (departmentId.HasValue && departmentId != Guid.Empty)
                query = query.Where(e => e.EmployeeBasicDetail.DepartmentId == departmentId);

            if (designationId.HasValue && designationId != Guid.Empty)
                query = query.Where(e => e.EmployeeBasicDetail.DesignationId == designationId);

            if (financialYearId.HasValue && financialYearId != Guid.Empty)
                query = query.Where(e => e.UtilityFinancialYearId == financialYearId);

            if (arrearMasterId.HasValue && arrearMasterId != Guid.Empty)
                query = query.Where(e => e.ArrearMasterId == arrearMasterId);

            // Apply only Date Range filter
            if (fromDate.HasValue && toDate.HasValue)
            {
                query = query.Where(e =>
                    e.MonthYearOFArrear >= fromDate.Value &&
                    e.MonthYearOFArrear <= toDate.Value);
            }
            else if (fromDate.HasValue) // only fromDate
            {
                query = query.Where(e => e.MonthYearOFArrear >= fromDate.Value);
            }
            else if (toDate.HasValue) // only toDate
            {
                query = query.Where(e => e.MonthYearOFArrear <= toDate.Value);
            }

            return await query.ToListAsync();
        }



    }
}
