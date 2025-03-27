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
        private readonly ITenantDbContextFactory _dbContextFactory;
        public Bonus_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<BonusParameter> CreateBonusParameter(BonusParameter bonusParameter)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(bonusParameter);
            _SD_NemoDbContext.SaveChanges();
            return bonusParameter;
        }

        public List<BonusParameter> BonusParameterList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.BonusParameters
                .ToList();
        }

        public async Task<BonusParameter> BonusParameterById(Guid guidBonusParameterId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var bonus = await _SD_NemoDbContext.BonusParameters
                               .FirstOrDefaultAsync(x => x.BonusParameterId == guidBonusParameterId);
            return bonus;

        }
        public async Task<BonusParameter> BonusParameterUpdate(BonusParameter bonusParameter)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(bonusParameter).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusParameter;
        }

        public async Task<bool> DeleteBonusParameter(Guid guidBonusParameterId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var bonusToDelet = await _SD_NemoDbContext.BonusParameters.FirstOrDefaultAsync(x => x.BonusParameterId == guidBonusParameterId);
            var result = _SD_NemoDbContext.BonusParameters.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




       




        //Bonus Employee Eligible......................x..........................x................................x...............................x



        public async Task<EmployeeEligibiltyDetail> CreateBonusEmployeeEligibilty(EmployeeEligibiltyDetail employeeEligibiltyDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeEligibiltyDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeEligibiltyDetail;
        }





        public List<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeEligibiltyDetails.Include(B => B.EmployeeBasicDetail).Include(F=>F.utilityFinancialYear)
                .ToList();
        }

        public async Task<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var bonus = await _SD_NemoDbContext.EmployeeEligibiltyDetails.FindAsync(BonusEligibiltyDetailId);

            return bonus;

        }
        public async Task<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyUpdate(EmployeeEligibiltyDetail employeeEligibiltyDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeEligibiltyDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeEligibiltyDetail;
        }

        public async Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var bonusToDelet = await _SD_NemoDbContext.EmployeeEligibiltyDetails.FirstOrDefaultAsync(x => x.EmployeeEligibiltyDetailId == BonusEligibiltyDetailId);
            var result = _SD_NemoDbContext.EmployeeEligibiltyDetails.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
        //GetEmployeeDetails Standard code case check 5 --------------------------x----------------------------x------------------------x------------------------------------x
        public async Task<List<EmployeeDetailsResponseModelDto>> GetEmployeeDetails(Guid companyBranchId, int startYear, int startMonth, int endYear, int endMonth)

        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            foreach (var Data in employeeEligibiltyDetails)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return employeeEligibiltyDetails;
        }


        public UtilityFinancialYear GetFinancialYearById(Guid financialYearId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            // Retrieve the financial year from the database
            return _SD_NemoDbContext.UtilityFinancialYears.FirstOrDefault(fy => fy.UtilityFinancialYearId == financialYearId);
        }


        public List<(int Year, int Month)> GetYearMonthRange(string startingYearMonth, string endingYearMonth)
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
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






        public List<EmployeeEligibiltyDetail> EmployeeEligibiltyByFinancialYearId(Guid financialYearId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            return _SD_NemoDbContext.EmployeeEligibiltyDetails.Where(x => x.UtilityFinancialYearId == financialYearId)
                .AsNoTracking()
                  .Include(B => B.BonusRule).ThenInclude(p => p.BonusParameter)
              
               .ToList();


        }


        public async Task<List<FixedSalaryResponseModelDto>> GetEmployeeDetailDynamicSalary(Guid employeeId, int year, int month)
        {
            using var _SD_NemoDbContext = GetDbContext();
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
                .Include(s => s.CompanyBranch).ThenInclude(ba =>ba.BranchAddressDetails)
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
                CompanyBranchs = s.Salary.CompanyBranch

            }).ToList();
        }



        public async Task<MinimumWages> MinimumwagesAmountByStateAndCategory(Guid? LocationId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var bonus = await _SD_NemoDbContext.MinimumWages
                .FirstOrDefaultAsync(x => x.LocationId == LocationId);

            return bonus;
        }



        public async Task AddBonusCalculationAsync(BonusCalculation bonusCalculation)
        {
            using var _SD_NemoDbContext = GetDbContext();
            await _SD_NemoDbContext.BonusCalculations.AddAsync(bonusCalculation);
            await _SD_NemoDbContext.SaveChangesAsync();
        }


    }
}
