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
            return result.BonusParameters.Include(u => u.utilityFinancialYear)
                .ToList();
        }

        public async Task<BonusParameter> BonusParameterById(Guid guidBonusParameterId)
        {

            var bonus = await _SD_NemoDbContext.BonusParameters.Include(u => u.utilityFinancialYear)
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




        //Bonus Parameter......................x..........................x................................x...............................x



        public async Task<BonusRuleRate> CreateBonusRuleRate(BonusRuleRate bonusRuleRate)
        {
            var result = await _SD_NemoDbContext.AddAsync(bonusRuleRate);
            _SD_NemoDbContext.SaveChanges();
            return bonusRuleRate;
        }

        public List<BonusRuleRate> BonusRuleRateList()
        {
            var result = _SD_NemoDbContext;
            return result.BonusRuleRates.ToList();
        }

        //var employee = await _SD_NemoDbContext.EmployeeBasicDetails.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).Include(Ds => Ds.Designation).Include(D => D.Department).Include(D => D.Manager)
        //       .FirstOrDefaultAsync(x => x.EmployeeId == GuidEmployeeId);           
        //    return employee;

        public async Task<BonusRuleRate> BonusRuleRateById(Guid guidBonusRuleRateId)
        {

            var bonus = await _SD_NemoDbContext.BonusRuleRates.Include(C => C.CompanyBranch).Include(m => m.MinimumWagesCategory).Include(m => m.Department).Include(m => m.Designation)
                            .FirstOrDefaultAsync(x => x.BonusRuleRateId == guidBonusRuleRateId);

            return bonus;

        }
        public async Task<BonusRuleRate> BonusRuleRateUpdate(BonusRuleRate bonusRuleRate)
        {
            _SD_NemoDbContext.Entry(bonusRuleRate).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusRuleRate;
        }

        //public async Task<bool> DeleteBonusRuleRate(Guid guidBonusRuleRateId)
        //{
        //    var bonusToDelet = await _SD_NemoDbContext.BonusRuleRates.FirstOrDefaultAsync(x => x.BonusRuleRateId == guidBonusRuleRateId);
        //    var result = _SD_NemoDbContext.BonusRuleRates.Remove(bonusToDelet);
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return true;
        //}

        public async Task<bool> DeleteBonusRuleRate(Guid guidBonusRuleRateId)
        {
            var bonusToDelete = await _SD_NemoDbContext.BonusRuleRates.FirstOrDefaultAsync(x => x.BonusRuleRateId == guidBonusRuleRateId);

            // Check if the entity exists
            if (bonusToDelete == null)
            {
                // Handle the case where the entity does not exist
                throw new InvalidOperationException("Bonus rule rate not found.");
            }

            _SD_NemoDbContext.BonusRuleRates.Remove(bonusToDelete);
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




        //public List<EmployeeBasicDetail> GetBonusEmployeeEligibiltyList(string startYear, string endYear)
        //{
        //    // Validate input years
        //    if (!int.TryParse(startYear, out int startYearInt) || !int.TryParse(endYear, out int endYearInt))
        //    {
        //        throw new ArgumentException("startYear and endYear must be valid integers.");
        //    }

        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeBasicDetails
        //        .Include(e => e.EmployeeCtcs)
        //            .ThenInclude(e => e.EmployeeCtcDetails)
        //        .Include(e => e.DepartmentId)
        //        .Include(e => e.EmployeeAttendances
        //            .Where(t => t.AttendanceYear != null &&
        //                        int.Parse(t.AttendanceYear) >= startYearInt &&
        //                        int.Parse(t.AttendanceYear) <= endYearInt))
        //        .ToList();
        //}


        //public List<EmployeeBasicDetail> GetBonusEmployeeEligibiltyList(string startYear, string endYear)
        //{
        //    // Validate input years
        //    if (!int.TryParse(startYear, out int startYearInt) || !int.TryParse(endYear, out int endYearInt))
        //    {
        //        throw new ArgumentException("startYear and endYear must be valid integers.");
        //    }

        //    // Retrieve data from the database
        //    var result = _SD_NemoDbContext.EmployeeBasicDetails
        //        .Include(e => e.EmployeeCtcs)
        //            .ThenInclude(e => e.EmployeeCtcDetails)
        //        .Include(e => e.DepartmentId)
        //        .Include(e => e.EmployeeAttendances)
        //        .ToList(); // Fetch data from the database

        //    // Apply filtering logic in memory
        //    return result.Where(e => e.EmployeeAttendances.Any(t =>
        //        t.AttendanceYear != null &&
        //        int.TryParse(t.AttendanceYear, out int attendanceYear) &&
        //        attendanceYear >= startYearInt &&
        //        attendanceYear <= endYearInt))
        //        .ToList();
        //}


        public List<EmployeeBasicDetail> GetBonusEmployeeEligibiltyList()
        {
            var result = _SD_NemoDbContext;
            return  result.EmployeeBasicDetails
                           .Include(e => e.EmployeeCtcs)
                               .ThenInclude(e => e.EmployeeCtcDetails)
                           .Include(e => e.DepartmentId)
                           .Include(e => e.EmployeeAttendances)
                           .ToList();

        }









        public List<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeEligibiltyDetails.ToList();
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




    }
}
