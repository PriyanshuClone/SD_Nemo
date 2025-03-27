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
    public class BonusRule_DL : IBonusRule_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public BonusRule_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<BonusRule> CreateBonusRule(BonusRule employeeGratuity)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeGratuity);
            _SD_NemoDbContext.SaveChanges();
            return employeeGratuity;
        }

        public List<BonusRule> BonusRuleList()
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

                          join bn in _SD_NemoDbContext.BonusParameters
                                on br.BonusParameterId equals bn.BonusParameterId into bnGroup
                          from bn in bnGroup.DefaultIfEmpty() // Left join with BonusParameter

                          select new BonusRule
                          {
                              Id = br.Id,
                              BonusRuleLimit = br.BonusRuleLimit,
                              EffectiveDate = br.EffectiveDate,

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
                              BonusParameterId = br.BonusParameterId,
                              BonusParameter = bn != null ? new BonusParameter
                              {
                                  BonusParameterId = bn.BonusParameterId,
                                  EligbiltyMaxSalaryLimit = bn.EligbiltyMaxSalaryLimit,
                                  MinimumWorkingDays = bn.MinimumWorkingDays
                                  // Map properties of Designation if needed
                              } : null,


                              Status = br.Status
                          }).ToList();

            return result;
        }



        public async Task<BonusRule> BonusRuleById(Guid guidBonusRuleId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await (from br in _SD_NemoDbContext.BonusRules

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

                                join bn in _SD_NemoDbContext.BonusParameters
                                  on br.BonusParameterId equals bn.BonusParameterId into bnGroup
                                from bn in bnGroup.DefaultIfEmpty() // Left join with BonusParameter

                                where br.Id == guidBonusRuleId // Filter by BonusRuleId

                                select new BonusRule
                                {
                                    Id = br.Id,
                                    BonusRuleLimit = br.BonusRuleLimit,
                                    EffectiveDate = br.EffectiveDate,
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
                                    BonusParameterId = br.BonusParameterId,
                                    BonusParameter = bn != null ? new BonusParameter
                                    {
                                        BonusParameterId = bn.BonusParameterId,
                                        EligbiltyMaxSalaryLimit = bn.EligbiltyMaxSalaryLimit,
                                        MinimumWorkingDays = bn.MinimumWorkingDays
                                        // Map properties of Designation if needed
                                    } : null,

                                    Status = br.Status
                                }).FirstOrDefaultAsync(); // Get the first matching result

            return result;
        }

        public List<BonusRule> BonusRuleCommanById(Guid guidBonusRuleId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            return _SD_NemoDbContext.BonusRules.Where(x => x.Id == guidBonusRuleId)
                 .AsNoTracking()
                   .Include(B => B.CompanyBranch)
                .Include(D => D.Designation).Include(d => d.Department)
                .Include(w => w.MinimumWagesCategory)
                .ToList();

        }

        public async Task<BonusRule> BonusRuleUpdate(BonusRule bonusRule)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(bonusRule).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusRule;
        }

        public async Task<bool> DeleteBonusRule(Guid guidBonusRuleId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var bonusRuleToDelet = await _SD_NemoDbContext.BonusRules.FirstOrDefaultAsync(x => x.Id == guidBonusRuleId);
            var result = _SD_NemoDbContext.BonusRules.Remove(bonusRuleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
