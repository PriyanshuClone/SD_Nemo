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
    public class Bonus_DL : IBonus_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Bonus_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<BonusParameter> CreateBonusParameter(BonusParameter bonusParameter)
        {
            var result = await _SD_NemoDbContext.AddAsync(bonusParameter);
            _SD_NemoDbContext.SaveChanges();
            return bonusParameter;
        }

        public List<BonusParameter> BonusParameterList()
        {
            var result = _SD_NemoDbContext;
            return result.BonusParameters
                .ToList();
        }

        public async Task<BonusParameter> BonusParameterById(Guid guidBonusParameterId)
        {

            var bonus = await _SD_NemoDbContext.BonusParameters
                               .FirstOrDefaultAsync(x => x.BonusParameterId == guidBonusParameterId);
            return bonus;

        }
        public async Task<BonusParameter> BonusParameterUpdate(BonusParameter bonusParameter)
        {
            _SD_NemoDbContext.Entry(bonusParameter).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusParameter;
        }

        public async Task<bool> DeleteBonusParameter(Guid guidBonusParameterId)
        {
            var bonusToDelet = await _SD_NemoDbContext.BonusParameters.FirstOrDefaultAsync(x => x.BonusParameterId == guidBonusParameterId);
            var result = _SD_NemoDbContext.BonusParameters.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }









        //Bonus Employee Eligible......................x..........................x................................x...............................x



        public async Task<EmployeeEligibiltyDetail> CreateBonusEmployeeEligibilty(EmployeeEligibiltyDetail employeeEligibiltyDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeEligibiltyDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeEligibiltyDetail;
        }





        public List<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyList(Guid branchId, Guid financialYearId)
        {
            return _SD_NemoDbContext.EmployeeEligibiltyDetails
                .AsNoTracking()
                .Include(e => e.EmployeeBasicDetail)
                .Include(e => e.utilityFinancialYear)
                .Include(e => e.EmployeeBasicDetail) // Only if needed
                .Include(e => e.BonusCalculations) // Navigation property required
                .Where(e => e.utilityFinancialYear.UtilityFinancialYearId == financialYearId &&
                            e.EmployeeBasicDetail.CompanyBranchId == branchId)
                .ToList();
        }




        public async Task<List<BonusCalculation>> BonusCalculationDetailOFEmployee(Guid employeeEligibilityDetailId)
        {
            return await _SD_NemoDbContext.BonusCalculations
                .Where(b => b.EmployeeEligibiltyDetailId == employeeEligibilityDetailId)
                .OrderBy(b => b.Month.Value.Year)
                .ThenBy(b => b.Month.Value.Month)
                .ToListAsync();
        }

        public async Task<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId)
        {

            var bonus = await _SD_NemoDbContext.EmployeeEligibiltyDetails.FindAsync(BonusEligibiltyDetailId);

            return bonus;

        }
        public async Task<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyUpdate(EmployeeEligibiltyDetail employeeEligibiltyDetail)
        {
            _SD_NemoDbContext.Entry(employeeEligibiltyDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeEligibiltyDetail;
        }

        public async Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId)
        {
            var bonusToDelet = await _SD_NemoDbContext.EmployeeEligibiltyDetails.FirstOrDefaultAsync(x => x.EmployeeEligibiltyDetailId == BonusEligibiltyDetailId);
            var result = _SD_NemoDbContext.EmployeeEligibiltyDetails.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }





        //GetEmployeeDetails Standard code case check 1 --------------------------x----------------------------x------------------------x------------------------------------x


        //public async Task<EmployeeDetailsResponseModelDto> GetEmployeeDetails(Guid employeeId, int startYear, int startMonth, int endYear, int endMonth)
        //{
        //    var totalAttendanceDays = await _SD_NemoDbContext.EmployeeAttendances
        //        .Where(ea => ea.EmployeeId == employeeId &&
        //                     (ea.AttendanceYear + "-" + ea.AttendanceMonth)
        //                        .CompareTo($"{startYear}-{startMonth:D2}") >= 0 &&
        //                     (ea.AttendanceYear + "-" + ea.AttendanceMonth)
        //                        .CompareTo($"{endYear}-{endMonth:D2}") <= 0)
        //        .SumAsync(ea => ea.TotalDaysPayable);

        //    var fixedSalary = await _SD_NemoDbContext.EmployeeCtcDetails
        //        .Include(ecd => ecd.PayHead)
        //        .Where(ecd => ecd.EmployeeCtc.EmployeeId == employeeId &&
        //                      ecd.PayHead.PayHeadName == "basic")
        //        .Select(ecd => ecd.Value)
        //        .FirstOrDefaultAsync();

        //    var employee = await _SD_NemoDbContext.EmployeeBasicDetails
        //        .Include(e => e.Department)
        //        .Include(e => e.Designation)
        //        .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

        //    if (employee == null)
        //    {
        //        return null; // Or handle error.
        //    }

        //    return new EmployeeDetailsResponseModelDto
        //    {
        //        EmployeeId = employee.EmployeeId,
        //        EmployeeCode = employee.EmployeeCode,
        //        EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeMiddleName} {employee.EmployeeLastName}".Trim(),
        //        DepartmentName = employee.Department?.DepartmentName,
        //        DesignationName = employee.Designation?.DesignationName,
        //        TotalAttendanceDays = (int)totalAttendanceDays,
        //        FixedSalary = fixedSalary
        //    };
        //}

        //GetEmployeeDetails Standard code case check 2 --------------------------x----------------------------x------------------------x------------------------------------x

        //public async Task<EmployeeDetailsResponseModelDto> GetEmployeeDetails(Guid employeeId, int startYear, int startMonth, int endYear, int endMonth)
        //{
        //    // Month-to-number mapping
        //    var monthToNumber = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        //    {
        //           { "January", 1 }, { "February", 2 }, { "March", 3 }, { "April", 4 },
        //           { "May", 5 }, { "June", 6 }, { "July", 7 }, { "August", 8 },
        //           { "September", 9 }, { "October", 10 }, { "November", 11 }, { "December", 12 }
        //    };

        //    // Fetch attendance data and filter using year and month ranges
        //    var totalAttendanceDays = await _SD_NemoDbContext.EmployeeAttendances
        //        .Where(ea => ea.EmployeeId == employeeId &&
        //                     ea.AttendanceYear != null &&
        //                     monthToNumber.ContainsKey(ea.AttendanceMonth) &&
        //                     (
        //                         // Convert AttendanceYear and AttendanceMonth to a comparable date format
        //                         (Convert.ToInt32(ea.AttendanceYear) > startYear ||
        //                          (Convert.ToInt32(ea.AttendanceYear) == startYear &&
        //                           monthToNumber[ea.AttendanceMonth] >= startMonth)) &&
        //                         (Convert.ToInt32(ea.AttendanceYear) < endYear ||
        //                          (Convert.ToInt32(ea.AttendanceYear) == endYear &&
        //                           monthToNumber[ea.AttendanceMonth] <= endMonth))
        //                     ))
        //        .SumAsync(ea => ea.TotalDaysPayable);

        //    // Fetch "basic" salary for the employee
        //    var fixedSalary = await _SD_NemoDbContext.EmployeeCtcDetails
        //        .Include(ecd => ecd.PayHead)
        //        .Where(ecd => ecd.EmployeeCtc.EmployeeId == employeeId &&
        //                      ecd.PayHead.PayHeadName == "basic")
        //        .Select(ecd => ecd.Value)
        //        .FirstOrDefaultAsync();

        //    // Fetch basic employee details
        //    var employee = await _SD_NemoDbContext.EmployeeBasicDetails
        //        .Include(e => e.Department)
        //        .Include(e => e.Designation)
        //        .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

        //    if (employee == null)
        //    {
        //        return null; // Or handle the error
        //    }

        //    return new EmployeeDetailsResponseModelDto
        //    {
        //        EmployeeId = employee.EmployeeId,
        //        EmployeeCode = employee.EmployeeCode,
        //        EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeMiddleName} {employee.EmployeeLastName}".Trim(),
        //        DepartmentName = employee.Department?.DepartmentName,
        //        DesignationName = employee.Designation?.DesignationName,
        //        TotalAttendanceDays = (int)totalAttendanceDays,
        //        FixedSalary = fixedSalary
        //    };
        //}

        //GetEmployeeDetails Standard code case check 3 --------------------------x----------------------------x------------------------x------------------------------------x


        //    public async Task<EmployeeDetailsResponseModelDto> GetEmployeeDetails(Guid employeeId, int startYear, int startMonth, int endYear, int endMonth)
        //    {
        //        // Month-to-number mapping
        //        var monthToNumber = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        //{
        //    { "January", 1 }, { "February", 2 }, { "March", 3 }, { "April", 4 },
        //    { "May", 5 }, { "June", 6 }, { "July", 7 }, { "August", 8 },
        //    { "September", 9 }, { "October", 10 }, { "November", 11 }, { "December", 12 }
        //};

        //        // Fetch data from the database and filter in-memory
        //        var attendanceRecords = await _SD_NemoDbContext.EmployeeAttendances
        //            .Where(ea => ea.EmployeeId == employeeId && ea.AttendanceYear != null && monthToNumber.ContainsKey(ea.AttendanceMonth))
        //            .AsNoTracking()
        //            .ToListAsync();

        //        var filteredAttendance = attendanceRecords
        //            .Where(ea =>
        //            {
        //                int year = Convert.ToInt32(ea.AttendanceYear);
        //                int month = monthToNumber[ea.AttendanceMonth];

        //                return (year > startYear || (year == startYear && month >= startMonth)) &&
        //                       (year < endYear || (year == endYear && month <= endMonth));
        //            })
        //            .Sum(ea => ea.TotalDaysPayable);

        //        // Fetch "basic" salary for the employee
        //        var fixedSalary = await _SD_NemoDbContext.EmployeeCtcDetails
        //            .Include(ecd => ecd.PayHead)
        //            .Where(ecd => ecd.EmployeeCtc.EmployeeId == employeeId &&
        //                          ecd.PayHead.PayHeadName == "basic")
        //            .Select(ecd => ecd.Value)
        //            .FirstOrDefaultAsync();

        //        // Fetch basic employee details
        //        var employee = await _SD_NemoDbContext.EmployeeBasicDetails
        //            .Include(e => e.Department)
        //            .Include(e => e.Designation)
        //            .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

        //        if (employee == null)
        //        {
        //            return null; // Or handle the error
        //        }

        //        return new EmployeeDetailsResponseModelDto
        //        {
        //            EmployeeId = employee.EmployeeId,
        //            EmployeeCode = employee.EmployeeCode,
        //            EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeMiddleName} {employee.EmployeeLastName}".Trim(),
        //            DepartmentName = employee.Department?.DepartmentName,
        //            DesignationName = employee.Designation?.DesignationName,
        //            TotalAttendanceDays = (int)filteredAttendance,
        //            FixedSalary = fixedSalary
        //        };
        //    }

        //GetEmployeeDetails Standard code case check 4 --------------------------x----------------------------x------------------------x------------------------------------x

        //    public async Task<EmployeeDetailsResponseModelDto> GetEmployeeDetails(Guid employeeId, int startYear, int startMonth, int endYear, int endMonth)
        //    {
        //        // Define a mapping of month names to numbers
        //        var months = new[]
        //        {
        //    "January", "February", "March", "April", "May", "June",
        //    "July", "August", "September", "October", "November", "December"
        //};

        //        // Fetch records from the database
        //        var attendanceRecords = await _SD_NemoDbContext.EmployeeAttendances
        //            .Where(ea => ea.EmployeeId == employeeId && ea.AttendanceYear != null && months.Contains(ea.AttendanceMonth))
        //            .AsNoTracking()
        //            .ToListAsync();

        //        // Filter the records in-memory
        //        var filteredAttendance = attendanceRecords
        //            .Where(ea =>
        //            {
        //                // Convert AttendanceYear and AttendanceMonth to integers
        //                int year = int.TryParse(ea.AttendanceYear, out var y) ? y : 0;
        //                int month = Array.IndexOf(months, ea.AttendanceMonth) + 1;

        //                // Apply the date range filtering
        //                return (year > startYear || (year == startYear && month >= startMonth)) &&
        //                       (year < endYear || (year == endYear && month <= endMonth));
        //            })
        //            .Sum(ea => ea.TotalDaysPayable);

        //        // Fetch "basic" salary for the employee
        //        var fixedSalary = await _SD_NemoDbContext.EmployeeCtcDetails
        //            .Include(ecd => ecd.PayHead)
        //            .Where(ecd => ecd.EmployeeCtc.EmployeeId == employeeId &&
        //                          ecd.PayHead.PayHeadName == "basic")
        //            .Select(ecd => ecd.Value)
        //            .FirstOrDefaultAsync();

        //        // Fetch basic employee details
        //        var employee = await _SD_NemoDbContext.EmployeeBasicDetails
        //            .Include(e => e.Department)
        //            .Include(e => e.Designation)
        //            .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

        //        if (employee == null)
        //        {
        //            return null; // Or handle the error
        //        }

        //        return new EmployeeDetailsResponseModelDto
        //        {
        //            EmployeeId = employee.EmployeeId,
        //            EmployeeCode = employee.EmployeeCode,
        //            EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeMiddleName} {employee.EmployeeLastName}".Trim(),
        //            DepartmentName = employee.Department?.DepartmentName,
        //            DesignationName = employee.Designation?.DesignationName,
        //            TotalAttendanceDays = (int)filteredAttendance,
        //            FixedSalary = fixedSalary
        //        };
        //    }

        //GetEmployeeDetails Standard code case check 5 --------------------------x----------------------------x------------------------x------------------------------------x

        public async Task<PayHead> GetBonusPayHeadByBranchAsync(Guid companyBranchId, string payHeadName)
        {
            return await _SD_NemoDbContext.PayHeads
                .Include(p => p.PayHeadGroup)
                    .ThenInclude(pg => pg.PayHeadGroupMappings)
                .Where(p => p.PayHeadName == payHeadName &&
                            p.PayHeadGroup.PayHeadGroupMappings.Any(m => m.CompanyBranchId == companyBranchId))
                .FirstOrDefaultAsync();
        }


        public async Task<BonusFreezing?> GetLatestBonusFreezingByFinancialYearAsync(
    Guid companyBranchId,
    Guid financialYearId,
    int financialYearStartMonth,
    int financialYearEndMonth)
        {
            // Convert month names to numbers for sorting (April to March cycle supported)
            var monthMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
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

            var bonusFreezings = await _SD_NemoDbContext.BonusFreezings
                .Where(bf => bf.CompanyBranchId == companyBranchId &&
                             bf.UtilityFinancialYearId == financialYearId)
                .ToListAsync();

            if (!bonusFreezings.Any())
                return null;

            // Filter only those months within the given start-end range
            var validFreezings = bonusFreezings
                .Where(bf => monthMap.ContainsKey(bf.EndMonth))
                .Select(bf => new
                {
                    Data = bf,
                    MonthNumber = monthMap[bf.EndMonth]
                })
                .Where(x =>
                    financialYearStartMonth <= financialYearEndMonth
                        ? x.MonthNumber >= financialYearStartMonth && x.MonthNumber <= financialYearEndMonth
                        : x.MonthNumber >= financialYearStartMonth || x.MonthNumber <= financialYearEndMonth // e.g., April (4) to March (3)
                )
                .OrderByDescending(x => x.MonthNumber)
                .FirstOrDefault();

            return validFreezings?.Data;
        }





        public class BonusPeriodResult
        {
            public int StartYear { get; set; }
            public int StartMonth { get; set; }
            public int? EndYear { get; set; }
            public int? EndMonth { get; set; }
        }

        public async Task<BonusPeriodResult> GetBonusPeriodCalculationAsync(
      string category,
      string? lastMonth,
      int financialStartYear,
      int financialStartMonth,
      int financialEndYear,
      int financialEndMonth)
        {
            var monthMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        { "January", 1 }, { "February", 2 }, { "March", 3 },
        { "April", 4 }, { "May", 5 }, { "June", 6 },
        { "July", 7 }, { "August", 8 }, { "September", 9 },
        { "October", 10 }, { "November", 11 }, { "December", 12 }
    };

            int? lastMonthNumber = null;
            if (!string.IsNullOrWhiteSpace(lastMonth) && monthMap.ContainsKey(lastMonth))
                lastMonthNumber = monthMap[lastMonth];

            int startMonth, startYear;

            if (lastMonthNumber == null)
            {
                startMonth = financialStartMonth;
                startYear = financialStartYear;
            }
            else
            {
                startMonth = lastMonthNumber.Value + 1;
                startYear = financialStartYear;

                if (startMonth > 12)
                {
                    startMonth = 1;
                    startYear += 1;
                }
            }

            int? endMonth = null;
            int? endYear = null;

            switch (category.ToLower())
            {
                case "monthly":
                    endMonth = null;
                    endYear = null;
                    break;

                case "quarterly":
                    endMonth = startMonth + 2;
                    endYear = startYear;

                    if (endMonth > 12)
                    {
                        endMonth -= 12;
                        endYear += 1;
                    }
                    break;

                case "halfyearly":
                    endMonth = startMonth + 5;
                    endYear = startYear;

                    if (endMonth > 12)
                    {
                        endMonth -= 12;
                        endYear += 1;
                    }
                    break;

                case "annually":
                    endMonth = financialEndMonth;
                    endYear = financialEndYear;
                    break;

                default:
                    throw new ArgumentException("Invalid category");
            }

            return new BonusPeriodResult
            {
                StartYear = startYear,
                StartMonth = startMonth,
                EndYear = endYear,
                EndMonth = endMonth
            };
        }







        public async Task<List<EmployeeDetailsResponseModelDto>> GetEmployeeDetails(Guid companyBranchId, int startYear, int startMonth, int? endYear, int? endMonth)

        {
            // Define a mapping of month names to numbers
            var months = new[]
            {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

            // Fetch all attendance records for employees in the specified branch
            var attendanceRecords = await _SD_NemoDbContext.EmployeeAttendances
                .Include(ea => ea.EmployeeBasicDetail)
                .Where(ea => ea.EmployeeBasicDetail.CompanyBranchId == companyBranchId &&
                             ea.AttendanceYear != null &&
                             months.Contains(ea.AttendanceMonth))
                .AsNoTracking()
                .ToListAsync();

            // Filter attendance records in memory based on the date range
            var filteredAttendance = attendanceRecords
                .Where(ea =>
                {
                    int year = int.TryParse(ea.AttendanceYear, out var y) ? y : 0;
                    int month = Array.IndexOf(months, ea.AttendanceMonth) + 1;

                    return (year > startYear || (year == startYear && month >= startMonth)) &&
                           (year < endYear || (year == endYear && month <= endMonth));
                })
                .GroupBy(ea => ea.EmployeeId)
                .Select(group => new
                {
                    EmployeeId = group.Key,
                    TotalAttendanceDays = group.Sum(ea => ea.TotalDaysPayable ?? 0)
                })
                .ToList();

            // Fetch employee basic details for the branch
            var employees = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Where(e => e.CompanyBranchId == companyBranchId)
                .ToListAsync();

            // Fetch fixed salaries for all employees in the branch
            var salaries = await _SD_NemoDbContext.EmployeeCtcDetails
                .Include(ecd => ecd.EmployeeCtc)
                .Include(ecd => ecd.PayHead)
                .Where(ecd => ecd.EmployeeCtc.EmployeeBasicDetail.CompanyBranchId == companyBranchId &&
                              ecd.PayHead.PayHeadName == "basic")
                .ToListAsync();

            // Map data to the response DTO
            var employeeDetails = employees.Select(employee =>
            {
                var attendance = filteredAttendance.FirstOrDefault(a => a.EmployeeId == employee.EmployeeId);
                var salary = salaries.FirstOrDefault(s => s.EmployeeCtc.EmployeeId == employee.EmployeeId);

                return new EmployeeDetailsResponseModelDto
                {
                    EmployeeId = employee.EmployeeId,
                    EmployeeCode = employee.EmployeeCode,
                    EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeMiddleName} {employee.EmployeeLastName}".Trim(),
                    DepartmentName = employee.Department?.DepartmentName,
                    DesignationName = employee.Designation?.DesignationName,
                    TotalAttendanceDays = attendance?.TotalAttendanceDays ?? 0,
                    FixedSalary = salary?.Value,
                    CompanyBranchID = employee.CompanyBranchId,
                    DepartmentId = employee.DepartmentId,
                    DesignationId = employee.DesignationId,

                };
            }).ToList();

            return employeeDetails;
        }






        //BonusRuleList--------------------------------------------------------------------------------------------------------------------------------------------------------------
        public List<BonusRule> BonusRuleList(Guid companyBranchId)
        {
            var result = (from br in _SD_NemoDbContext.BonusRules

                          join cb in _SD_NemoDbContext.CompanyBranches
                              on br.CompanyBranchID equals cb.Id into cbGroup
                          from cb in cbGroup.DefaultIfEmpty() // Left join with CompanyBranch

                          join mwc in _SD_NemoDbContext.MinimumWagesCategories
                              on br.MinimumWagesCategoryId equals mwc.Id into mwcGroup
                          from mwc in mwcGroup.DefaultIfEmpty() // Left join with MinimumWagesCategory

                          join dept in _SD_NemoDbContext.Departments
                              on br.DepartmentId equals dept.DepartmentId into deptGroup
                          from dept in deptGroup.DefaultIfEmpty() // Left join with Department

                          join des in _SD_NemoDbContext.Designations
                              on br.DesignationId equals des.Id into desGroup
                          from des in desGroup.DefaultIfEmpty() // Left join with Designation

                          where br.CompanyBranchID == companyBranchId // Filter by BranchID


                          select new BonusRule
                          {
                              Id = br.Id,
                              BonusRuleLimit = br.BonusRuleLimit,
                              CompanyBranchID = br.CompanyBranchID,
                              CompanyBranch = cb != null ? new CompanyBranch
                              {
                                  Id = cb.Id,
                                  CompanyBranchName = cb.CompanyBranchName
                                  // Map properties of CompanyBranch if needed
                              } : null,
                              MinimumWagesCategoryId = br.MinimumWagesCategoryId,
                              MinimumWagesCategory = mwc != null ? new MinimumWagesCategory
                              {
                                  Id = mwc.Id,
                                  MinimumWagesCategoryName = mwc.MinimumWagesCategoryName
                                  // Map properties of MinimumWagesCategory if needed
                              } : null,
                              DepartmentId = br.DepartmentId,
                              Department = dept != null ? new Department
                              {
                                  DepartmentId = dept.DepartmentId,
                                  DepartmentName = dept.DepartmentName
                                  // Map properties of Department if needed
                              } : null,
                              DesignationId = br.DesignationId,
                              Designation = des != null ? new Designation
                              {
                                  Id = des.Id,
                                  DesignationName = des.DesignationName
                                  // Map properties of Designation if needed
                              } : null,
                              Status = br.Status
                          }).ToList();

            return result;
        }


        //BONUS CALCULATION...........................X....................X............................X.......................X...........................X........................X




        public async Task<List<EmployeeEligibiltyDetail>> CreateBonusEmployeeEligibiltyBulk(List<EmployeeEligibiltyDetail> employeeEligibiltyDetails)
        {
            foreach (var Data in employeeEligibiltyDetails)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return employeeEligibiltyDetails;
        }


        public UtilityFinancialYear GetFinancialYearById(Guid financialYearId)
        {
            // Retrieve the financial year from the database
            return _SD_NemoDbContext.UtilityFinancialYears.FirstOrDefault(fy => fy.UtilityFinancialYearId == financialYearId);
        }


        public List<(int Year, int Month)> GetYearMonthRange(string startingYearMonth, string endingYearMonth)
        {
            var startParts = startingYearMonth.Split('-');
            int startYear = int.Parse(startParts[0]);
            int startMonth = int.Parse(startParts[1]);

            var endParts = endingYearMonth.Split('-');
            int endYear = int.Parse(endParts[0]);
            int endMonth = int.Parse(endParts[1]);

            var yearMonthList = new List<(int Year, int Month)>();

            for (int year = startYear; year <= endYear; year++)
            {
                int monthStart = (year == startYear) ? startMonth : 1;
                int monthEnd = (year == endYear) ? endMonth : 12;

                for (int month = monthStart; month <= monthEnd; month++)
                {
                    yearMonthList.Add((year, month));
                }
            }

            return yearMonthList;
        }






        public async Task<List<FixedSalaryResponseModelDto>> GetEmployeeDetailFixedSalary(Guid employeeId, int year, int month)
        {
            var months = new[]
            {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
            };

            // Convert month integer to month name
            string monthName = months[month - 1];
            string yearString = year.ToString();

            // Query the database
            var salaries = await _SD_NemoDbContext.Salaries
                .Include(s => s.SalaryDetails)
                    .ThenInclude(sd => sd.EmployeeCtcDetail)
                .Include(s => s.SalaryDetails)
                    .ThenInclude(sd => sd.PayHead)
                .Where(s => s.EmployeeId == employeeId &&
                            s.Month == monthName &&
                            s.SalaryYear == yearString)
                .Select(s => new
                {
                    Salary = s,
                    BasicValue = s.SalaryDetails
                        .Where(sd => sd.EmployeeCtcDetail.PayHead.PayHeadName == "Basic")
                        .Select(sd => sd.EmployeeCtcDetail.Value)
                        .FirstOrDefault()
                })
                .ToListAsync();

            // Map the results to a DTO if needed
            return salaries.Select(s => new FixedSalaryResponseModelDto
            {
                SalaryID = s.Salary.SalaryID,
                Month = s.Salary.Month,
                SalaryYear = s.Salary.SalaryYear,
                EmployeeId = s.Salary.EmployeeId,
                FixedBasicValue = s.BasicValue // Add Basic value to a new property if needed
            }).ToList();
        }






        //public List<EmployeeEligibiltyDetail> EmployeeEligibiltyByFinancialYearId(Guid financialYearId, string startMonth, string endMonth)
        //{
        //    return  _SD_NemoDbContext.EmployeeEligibiltyDetails
        //        .AsNoTracking()
        //                .Include(b => b.BonusRule)
        //                    .ThenInclude(p => p.BonusParameter)
        //        .Where(e => e.UtilityFinancialYearId == financialYearId && 
        //                    e.StartMonth == startMonth &&
        //                    e.EndMonth == endMonth)
        //        .ToList();
        //}
        public List<EmployeeEligibiltyDetail> EmployeeEligibiltyByFinancialYearId(Guid financialYearId, string startMonth, string endMonth)
        {
            return _SD_NemoDbContext.EmployeeEligibiltyDetails
                .AsNoTracking()
                .Include(e => e.BonusRule)
                    .ThenInclude(br => br.BonusParameter)
                .Include(e => e.EmployeeBasicDetail) // Include navigation to access BranchId
                .Where(e => e.UtilityFinancialYearId == financialYearId &&
                            e.StartMonth == startMonth &&
                            e.EndMonth == endMonth
                           )
                .ToList();
        }




        public async Task<List<FixedSalaryResponseModelDto>> GetEmployeeDetailDynamicSalary(Guid employeeId, int year, int month)
        {
            var months = new[]
            {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
            };

            // Convert month integer to month name
            string monthName = months[month - 1];
            string yearString = year.ToString();

            // Query the database
            var salaries = await _SD_NemoDbContext.Salaries
                .Include(s => s.CompanyBranch).ThenInclude(ba => ba.BranchAddressDetails)
                .Include(s => s.EmployeeBasicDetail)

                .Include(s => s.SalaryDetails)
                    .ThenInclude(sd => sd.PayHead)
                .Where(s => s.EmployeeId == employeeId &&
                            s.Month == monthName &&
                            s.SalaryYear == yearString)
                .Select(s => new
                {
                    Salary = s,
                    DynamicBasicValue = s.SalaryDetails
                        .Where(sd => sd.PayHead.PayHeadName == "Basic")
                        .Select(sd => sd.Amount)
                        .FirstOrDefault()
                })
                .ToListAsync();

            // Map the results to a DTO if needed
            return salaries.Select(s => new FixedSalaryResponseModelDto
            {
                SalaryID = s.Salary.SalaryID,
                Month = s.Salary.Month,
                SalaryYear = s.Salary.SalaryYear,
                EmployeeId = s.Salary.EmployeeId,
                FixedBasicValue = s.DynamicBasicValue, // Add Basic value to a new property if needed
                EmployeeBasicDetails = s.Salary.EmployeeBasicDetail,
                CompanyBranchs = s.Salary.CompanyBranch,
                MinimumWagesCategoryId = s.Salary.MinimumWagesCategoryId,
            }).ToList();
        }



        //public async Task<MinimumWages> MinimumwagesAmountByStateAndCategory(Guid? LocationId, Guid? MinimumWagesCategoryId)
        //{
        //    var bonus = await _SD_NemoDbContext.MinimumWages
        //        .FirstOrDefaultAsync(x => x.LocationId == LocationId);

        //    return bonus;
        //}

        public async Task<MinimumWages> MinimumwagesAmountByStateAndCategory(Guid? LocationId, Guid? MinimumWagesCategoryId)
        {
            var bonus = await _SD_NemoDbContext.MinimumWages
                .FirstOrDefaultAsync(x =>
                    x.LocationId == LocationId &&
                    x.MinimumWagesCategoryId == MinimumWagesCategoryId
                );

            return bonus;
        }



        public async Task AddBonusCalculationAsync(BonusCalculation bonusCalculation)
        {
            await _SD_NemoDbContext.BonusCalculations.AddAsync(bonusCalculation);
            await _SD_NemoDbContext.SaveChangesAsync();
        }





        //BonusFreezing -------------------------------------------------------------------------------------------------------------------------------


        public async Task<List<object>> GetDistinctMonthPairsByFinancialYearAsync(Guid utilityFinancialYearId)
        {
            var result = await _SD_NemoDbContext.EmployeeEligibiltyDetails
                .Where(e => e.UtilityFinancialYearId == utilityFinancialYearId)
                .Select(e => new { e.StartMonth, e.EndMonth })
                .Distinct() // Avoid repetition
                .ToListAsync();

            return result.Cast<object>().ToList();
        }


        public async Task<BonusFreezing> CreateBonusFreezing(BonusFreezing bonusFreezing)
        {
            var result = await _SD_NemoDbContext.AddAsync(bonusFreezing);
            _SD_NemoDbContext.SaveChanges();
            return bonusFreezing;
        }

        public List<BonusFreezing> BonusFreezingList()
        {

            var data = _SD_NemoDbContext.BonusFreezings
              .Include(x => x.Company)
              .Include(x => x.CompanyBranch)
              .ToList();
            return data;
        }





        public async Task<BonusFreezing> BonusFreezingById(Guid bonuFreezingID)
        {

            var bonus = await _SD_NemoDbContext.BonusFreezings
                               .Include(x => x.Company)
                               .Include(x => x.CompanyBranch)
                               .FirstOrDefaultAsync(x => x.BonusFreezingId == bonuFreezingID);
            return bonus;

        }









        public async Task<BonusFreezing> BonusFreezingUpdate(BonusFreezing bonusFreezing)
        {
            _SD_NemoDbContext.Entry(bonusFreezing).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusFreezing;
        }

        public async Task<bool> DeleteBonusFreezing(Guid bonuFreezingID)
        {
            var bonusToDelet = await _SD_NemoDbContext.BonusFreezings.FirstOrDefaultAsync(x => x.BonusFreezingId == bonuFreezingID);
            var result = _SD_NemoDbContext.BonusFreezings.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        // Bonus Report -----------------------------------------------




        public async Task<List<object>> GetBonusFreezingsByBranchAndYearAsync(Guid branchId, Guid financialYearId)
        {
            var result = await _SD_NemoDbContext.BonusFreezings
                .Where(bf => bf.CompanyBranchId == branchId && bf.UtilityFinancialYearId == financialYearId)
                .Select(bf => new
                {
                    bf.BonusFreezingId,
                    bf.TotalEmpoyees,
                    bf.TotalCTC,
                    bf.TotalCalculatedBonus,
                    bf.BonusPayRunDate,
                    bf.FreezeDate,
                    bf.CompanyId,
                    bf.CompanyBranchId,
                    bf.UtilityFinancialYearId,
                    bf.Status,
                    bf.CreatedDate,
                    bf.ModifiedDate,
                    bf.CreatedBy,
                    bf.ModifiedBy,
                    bf.DisbursementMonth,
                    bf.EndMonth,
                    bf.StartMonth
                })
                .ToListAsync();

            return result.Cast<object>().ToList();
        }


        public List<DepartmentBonusReportDto> GetDepartmentBonusReport()
        {
            var data = _SD_NemoDbContext.BonusCalculations
                .Include(b => b.EmployeeEligibiltyDetail)
                    .ThenInclude(e => e.EmployeeBasicDetail)
                        .ThenInclude(emp => emp.Department) // Assuming navigation exists
                .Where(b => b.Status == 1) // Optional filter
                .ToList();

            var grouped = data
                .GroupBy(b => b.EmployeeEligibiltyDetail.EmployeeBasicDetail.Department.DepartmentName)
                .Select(g => new DepartmentBonusReportDto
                {
                    DepartmentName = g.Key,
                    EmployeeCount = g.Select(x => x.EmployeeEligibiltyDetail.EmployeeId).Distinct().Count(),
                    TotalBonusValue = g.Sum(x => x.BonusCalculationValue ?? 0)
                })
                .ToList();

            return grouped;
        }





        //BonusDisbursment----------------------x-----------------------x----------------------x---------------------------x----------------------------x--------------------------x-----------------------x


        public async Task<BonusDisbursement> CreateBonusDisbursement(BonusDisbursement bonusDisbursement)
        {
            var result = await _SD_NemoDbContext.AddAsync(bonusDisbursement);
            _SD_NemoDbContext.SaveChanges();
            return bonusDisbursement;
        }

        public List<BonusDisbursement> BonusDisbursementList()
        {
            var result = _SD_NemoDbContext;
            return result.BonusDisbursements
                .Include(F => F.utilityFinancialYear)
                .Include(bf => bf.BonusFreezing)
                 .Include(b => b.CompanyBranch)
                 .Include(d => d.Department)
                .Include(dd => dd.Designation)

                .ToList();
        }

        public async Task<BonusDisbursement> BonusDisbursementById(Guid BonusDisbursementId)
        {

            var bonus = await _SD_NemoDbContext.BonusDisbursements
                .Include(F => F.utilityFinancialYear)
                .Include(bf => bf.BonusFreezing)
                 .Include(b => b.CompanyBranch)
                 .Include(d => d.Department)
                .Include(dd => dd.Designation)
                               .FirstOrDefaultAsync(x => x.BonusDisbursementId == BonusDisbursementId);
            return bonus;

        }
        public async Task<BonusDisbursement> BonusDisbursementUpdate(BonusDisbursement bonusDisbursement)
        {
            _SD_NemoDbContext.Entry(bonusDisbursement).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusDisbursement;
        }

        public async Task<bool> DeleteBonusDisbursement(Guid BonusDisbursementId)
        {
            var bonusToDelet = await _SD_NemoDbContext.BonusDisbursements.FirstOrDefaultAsync(x => x.BonusDisbursementId == BonusDisbursementId);
            var result = _SD_NemoDbContext.BonusDisbursements.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        public async Task<decimal?> GetTotalBonusCalculationValueByEligibilityIdAsync(Guid employeeEligibilityDetailId)
        {
            var totalBonus = await _SD_NemoDbContext.BonusCalculations
                .Where(b => b.EmployeeEligibiltyDetailId == employeeEligibilityDetailId)
                .SumAsync(b => b.BonusCalculationValue);

            return totalBonus;
        }


        public async Task AddEmployeeBonusDisbursmenDetail(EmployeeBonusDisbursmentDetail bonusDisbursmentDetail)
        {
            await _SD_NemoDbContext.EmployeeBonusDisbursmentDetails.AddAsync(bonusDisbursmentDetail);
            await _SD_NemoDbContext.SaveChangesAsync();
        }


        public async Task InsertBonusDisbursementPartsAsync(List<EmployeeBonusDisbursmentPartAmount> entries)
        {
            await _SD_NemoDbContext.EmployeeBonusDisbursmentPartAmounts.AddRangeAsync(entries);
            await _SD_NemoDbContext.SaveChangesAsync();
        }


        public async Task<List<EmployeeBonusDisbursementDto>> GetFromDisbursementDetails(string disbursementMonth, Guid utilityFinancialYearId)
        {
            return await _SD_NemoDbContext.EmployeeBonusDisbursmentDetails
                .Where(x => x.DisbursementMonth == disbursementMonth && x.UtilityFinancialYearId == utilityFinancialYearId)
                .Select(x => new EmployeeBonusDisbursementDto
                {
                    EmployeeId = x.EmployeeId,
                    DisbursementMonth = x.DisbursementMonth,
                    DisbursementAmount = x.DisbursementAmount
                })
                .ToListAsync();
        }

        public async Task<List<EmployeeBonusDisbursementDto>> GetFromPartAmounts(string disbursementMonth, Guid utilityFinancialYearId)
        {
            return await _SD_NemoDbContext.EmployeeBonusDisbursmentPartAmounts
                .Where(x => x.DisbursementMonth == disbursementMonth && x.UtilityFinancialYearId == utilityFinancialYearId)
                .Select(x => new EmployeeBonusDisbursementDto
                {
                    EmployeeId = x.EmployeeId,
                    DisbursementMonth = x.DisbursementMonth,
                    DisbursementAmount = x.DisbursementPartAmount
                })
                .ToListAsync();
        }




        //public async Task<List<BonusReportResponseDto>> GetBonusReport(Guid financialYearId, Guid branchId)
        //{
        //    var query = from e in _SD_NemoDbContext.EmployeeEligibiltyDetails
        //                join emp in _SD_NemoDbContext.EmployeeBasicDetails
        //                    on e.EmployeeId equals emp.EmployeeId
        //                where e.UtilityFinancialYearId == financialYearId
        //                      && emp.CompanyBranchId == branchId
        //                      && e.Status == 1
        //                select new
        //                {
        //                    e.EmployeeEligibiltyDetailId,
        //                    e.EmployeeId,
        //                    emp.EmployeeFirstName,
        //                    emp.Designation
        //                };

        //    var eligibilityList = await query.ToListAsync();

        //    var bonusReport = eligibilityList
        //        .GroupBy(x => new { x.EmployeeId, x.EmployeeName, x.Designation })
        //        .Select(g => new BonusReportResponseDto
        //        {
        //            EmployeeId = g.Key.EmployeeId,
        //            EmployeeName = g.Key.EmployeeName,
        //            Designation = g.Key.Designation,
        //            TotalPaidSalary = (from b in _SD_NemoDbContext.BonusCalculations
        //                               where g.Select(x => x.EmployeeEligibiltyDetailId).Contains(b.EmployeeEligibiltyDetailId)
        //                               select b.PaidSalary).Sum(),
        //            TotalBonusAmount = (from b in _SD_NemoDbContext.BonusCalculations
        //                                where g.Select(x => x.EmployeeEligibiltyDetailId).Contains(b.EmployeeEligibiltyDetailId)
        //                                select b.BonusWage).Sum()
        //        }).ToList();

        //    return bonusReport;
        //}


        public async Task<List<BonusReportResponseDto>> GetBonusReport(Guid financialYearId, Guid branchId)
        {
            var query = from eligibility in _SD_NemoDbContext.EmployeeEligibiltyDetails
                        join emp in _SD_NemoDbContext.EmployeeBasicDetails
                            on eligibility.EmployeeId equals emp.EmployeeId
                        where eligibility.UtilityFinancialYearId == financialYearId
                              && emp.CompanyBranchId == branchId
                              && eligibility.Status == 1
                              && emp.Status == 1
                        select new
                        {
                            eligibility.EmployeeEligibiltyDetailId,
                            eligibility.EmployeeId,
                            EmployeeName = emp.EmployeeFirstName + " " +
                                           (emp.EmployeeMiddleName ?? "") + " " +
                                           emp.EmployeeLastName,
                            emp.DesignationId
                        };

            var eligibilityList = await query.ToListAsync();

            var bonusReport = eligibilityList
                .GroupBy(x => new { x.EmployeeId, x.EmployeeName, x.DesignationId })
                .Select(g => new BonusReportResponseDto
                {
                    EmployeeId = g.Key.EmployeeId,
                    EmployeeName = g.Key.EmployeeName.Trim(),
                    Designation = _SD_NemoDbContext.Designations
                                    .Where(d => d.Id == g.Key.DesignationId)
                                    .Select(d => d.DesignationName)
                                    .FirstOrDefault(),
                    TotalPaidSalary = _SD_NemoDbContext.BonusCalculations
                                        .Where(b => g.Select(x => x.EmployeeEligibiltyDetailId).Contains(b.EmployeeEligibiltyDetailId))
                                        .Sum(b => (decimal?)b.PaidSalary) ?? 0,
                    TotalBonusAmount = _SD_NemoDbContext.BonusCalculations
                                        .Where(b => g.Select(x => x.EmployeeEligibiltyDetailId).Contains(b.EmployeeEligibiltyDetailId))
                                        .Sum(b => (decimal?)b.BonusWage) ?? 0
                }).ToList();

            return bonusReport;
        }




        //    public async Task<List<EmployeeBonusReportDto>> GetEmployeeBonusReport(
        //Guid financialYearId, Guid branchId, Guid departmentId, Guid designationId)
        //    {
        //        var query = from bc in _SD_NemoDbContext.BonusCalculations
        //                    join ed in _SD_NemoDbContext.EmployeeEligibiltyDetails
        //                        on bc.EmployeeEligibiltyDetailId equals ed.EmployeeEligibiltyDetailId
        //                    join emp in _SD_NemoDbContext.EmployeeBasicDetails
        //                        on ed.EmployeeId equals emp.EmployeeId
        //                    join dept in _SD_NemoDbContext.Departments on emp.DepartmentId equals dept.DepartmentId
        //                    join desig in _SD_NemoDbContext.Designations on emp.DesignationId equals desig.Id
        //                    join branch in _SD_NemoDbContext.CompanyBranches on emp.CompanyBranchId equals branch.Id
        //                    join mgr in _SD_NemoDbContext.EmployeeBasicDetails on emp.ManagerId equals mgr.EmployeeId into mgrJoin
        //                    from manager in mgrJoin.DefaultIfEmpty() // LEFT JOIN
        //                    where ed.UtilityFinancialYearId == financialYearId
        //                          && emp.CompanyBranchId == branchId
        //                          && emp.DepartmentId == departmentId
        //                          && emp.DesignationId == designationId
        //                    group new { bc, ed, emp, dept, desig, branch, manager } by new
        //                    {
        //                        emp.EmployeeId,
        //                        emp.EmployeeCode,
        //                        emp.EmployeeFirstName,
        //                        emp.EmployeeMiddleName,
        //                        emp.EmployeeLastName,
        //                        emp.Status,
        //                        emp.DateOfJoining,
        //                        emp.DateOfExit,
        //                        dept.DepartmentName,
        //                        desig.DesignationName,
        //                        branch.CompanyBranchName,
        //                        ed.TotalWorkingDays,
        //                        ed.FixedSalary,
        //                        ManagerName = manager != null
        //                              ? (manager.EmployeeFirstName + " " +
        //                                 (manager.EmployeeMiddleName ?? "") + " " +
        //                                 (manager.EmployeeLastName ?? "")).Trim()
        //                              : ""
        //                    }
        //                    into g
        //                    select new EmployeeBonusReportDto
        //                    {
        //                        EmployeeCode = g.Key.EmployeeCode,
        //                        EmployeeName = (g.Key.EmployeeFirstName + " " +
        //                                (g.Key.EmployeeMiddleName ?? "") + " " +
        //                                (g.Key.EmployeeLastName ?? "")).Trim(),
        //                        Head = g.Key.ManagerName,   // ✅ Manager Name as Head
        //                        Designation = g.Key.DesignationName,
        //                        Department = g.Key.DepartmentName,
        //                        Branch = g.Key.CompanyBranchName,
        //                        Status = g.Key.Status == 1 ? "Active" : "Inactive",
        //                        DOJ = g.Key.DateOfJoining,

        //                        TotalWorkingDays = g.Key.TotalWorkingDays,
        //                        BasicSalary = g.Key.FixedSalary,

        //                        TotalEarningFY = g.Sum(x => x.bc.PaidSalary ?? 0),
        //                        SalaryWithdrawnFY = g.Sum(x => x.bc.FixedSalary ?? 0),
        //                        Bonus = g.Sum(x => x.bc.BonusCalculationValue ?? 0),

        //                        // placeholders for now
        //                        LeavesAvailed = 0,
        //                        BalanceLeaves = 0,
        //                        LE = 0,
        //                        Total = g.Sum(x => (x.bc.PaidSalary ?? 0) + (x.bc.BonusCalculationValue ?? 0)),
        //                        AdvanceAdjusted = 0,
        //                        AlreadyPaid = 0,
        //                        NetPayable = g.Sum(x => (x.bc.BonusCalculationValue ?? 0)),

        //                        TallyEntryRemark = "",
        //                        Remarks = "",
        //                        WorkingPeriodYears = g.Key.DateOfJoining.HasValue
        //                            ? DateTime.Now.Year - g.Key.DateOfJoining.Value.Year
        //                            : 0
        //                    };

        //        return await query.ToListAsync();
        //    }


        public async Task<List<EmployeeBonusReportDto>> GetEmployeeBonusReport(
     Guid financialYearId,
     Guid branchId,
     Guid? departmentId,
     Guid? designationId)
        {
            var query = from bc in _SD_NemoDbContext.BonusCalculations
                        join ed in _SD_NemoDbContext.EmployeeEligibiltyDetails
                            on bc.EmployeeEligibiltyDetailId equals ed.EmployeeEligibiltyDetailId
                        join emp in _SD_NemoDbContext.EmployeeBasicDetails
                            on ed.EmployeeId equals emp.EmployeeId
                        join dept in _SD_NemoDbContext.Departments
                            on emp.DepartmentId equals dept.DepartmentId
                        join desig in _SD_NemoDbContext.Designations
                            on emp.DesignationId equals desig.Id
                        join branch in _SD_NemoDbContext.CompanyBranches
                            on emp.CompanyBranchId equals branch.Id
                        join mgr in _SD_NemoDbContext.EmployeeBasicDetails
                            on emp.ManagerId equals mgr.EmployeeId into mgrJoin
                        from manager in mgrJoin.DefaultIfEmpty() // LEFT JOIN
                        where ed.UtilityFinancialYearId == financialYearId
                              && emp.CompanyBranchId == branchId
                              && (!departmentId.HasValue || emp.DepartmentId == departmentId.Value)   // ✅ Optional Department
                              && (!designationId.HasValue || emp.DesignationId == designationId.Value) // ✅ Optional Designation
                        group new { bc, ed, emp, dept, desig, branch, manager } by new
                        {
                            emp.EmployeeId,
                            emp.EmployeeCode,
                            emp.EmployeeFirstName,
                            emp.EmployeeMiddleName,
                            emp.EmployeeLastName,
                            emp.Status,
                            emp.DateOfJoining,
                            emp.DateOfExit,
                            dept.DepartmentName,
                            desig.DesignationName,
                            branch.CompanyBranchName,
                            ed.TotalWorkingDays,
                            ed.FixedSalary,
                            ManagerName = manager != null
                                  ? (manager.EmployeeFirstName + " " +
                                     (manager.EmployeeMiddleName ?? "") + " " +
                                     (manager.EmployeeLastName ?? "")).Trim()
                                  : ""
                        }
                        into g
                        select new EmployeeBonusReportDto
                        {
                            EmployeeCode = g.Key.EmployeeCode,
                            EmployeeName = (g.Key.EmployeeFirstName + " " +
                                    (g.Key.EmployeeMiddleName ?? "") + " " +
                                    (g.Key.EmployeeLastName ?? "")).Trim(),
                            Head = g.Key.ManagerName,   // ✅ Manager Name as Head
                            Designation = g.Key.DesignationName,
                            Department = g.Key.DepartmentName,
                            Branch = g.Key.CompanyBranchName,
                            Status = g.Key.Status == 1 ? "Active" : "Inactive",
                            DOJ = g.Key.DateOfJoining,

                            TotalWorkingDays = g.Key.TotalWorkingDays,
                            BasicSalary = g.Key.FixedSalary,

                            TotalEarningFY = g.Sum(x => x.bc.PaidSalary ?? 0),
                            SalaryWithdrawnFY = g.Sum(x => x.bc.FixedSalary ?? 0),
                            Bonus = g.Sum(x => x.bc.BonusCalculationValue ?? 0),

                            LeavesAvailed = 0,
                            BalanceLeaves = 0,
                            LE = 0,
                            Total = g.Sum(x => (x.bc.PaidSalary ?? 0) + (x.bc.BonusCalculationValue ?? 0)),
                            AdvanceAdjusted = 0,
                            AlreadyPaid = 0,
                            NetPayable = g.Sum(x => (x.bc.BonusCalculationValue ?? 0)),

                            TallyEntryRemark = "",
                            Remarks = "",
                            WorkingPeriodYears = g.Key.DateOfJoining.HasValue
                                ? DateTime.Now.Year - g.Key.DateOfJoining.Value.Year
                                : 0
                        };

            return await query.ToListAsync();
        }




    }
}
