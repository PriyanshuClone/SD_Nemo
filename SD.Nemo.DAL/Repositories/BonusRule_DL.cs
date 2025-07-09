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
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public BonusRule_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<BonusRule> CreateBonusRule(BonusRule employeeGratuity)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeGratuity);
            _SD_NemoDbContext.SaveChanges();
            return employeeGratuity;
        }

        //public List<BonusRule> BonusRuleList()
        //{

        //    var result = _SD_NemoDbContext;
        //    return result.BonusRules
        //         .Include(B => B.CompanyBranch)
        //        .Include(D => D.Designation)
        //        .Include(d => d.Department)
        //        .Include(w => w.MinimumWagesCategory)
        //        .ToList();


        //    // First Case-------------------------------------------------------------------------

        //    //var result = _SD_NemoDbContext.BonusRules.Select(br => new BonusRule
        //    //{
        //    //    Id = br.Id,
        //    //    BonusRuleLimit = br.BonusRuleLimit,
        //    //    CompanyBranchID = br.CompanyBranchID,
        //    //    CompanyBranch = br.CompanyBranch,
        //    //    MinimumWagesCategoryId = br.MinimumWagesCategoryId,
        //    //    MinimumWagesCategory = br.MinimumWagesCategory,
        //    //    DepartmentId = br.DepartmentId,
        //    //    Department = br.Department,
        //    //    DesignationId = br.DesignationId,
        //    //    Designation = br.Designation,
        //    //    Status = br.Status
        //    //}).ToList();

        //    // Second Case-------------------------------------------------------------------------


        //    //var result = _SD_NemoDbContext.BonusRules
        //    //            .AsNoTracking() // Disable tracking for better performance
        //    // .Select(br => new BonusRule
        //    // {
        //    //          Id = br.Id,
        //    //          BonusRuleLimit = br.BonusRuleLimit,
        //    //          CompanyBranchID = br.CompanyBranchID,
        //    //          CompanyBranch = br.CompanyBranch != null ? new CompanyBranch
        //    //          {
        //    //                   // Map required properties here, handling null values if necessary
        //    //                   // Example: CompanyBranchName = br.CompanyBranch?.CompanyBranchName
        //    //          } : null,
        //    //          MinimumWagesCategoryId = br.MinimumWagesCategoryId,
        //    //          MinimumWagesCategory = br.MinimumWagesCategory != null ? new MinimumWagesCategory
        //    //          {
        //    //                  // Map required properties
        //    //          } : null,
        //    //         DepartmentId = br.DepartmentId,
        //    //         Department = br.Department != null ? new Department
        //    //         {
        //    //                // Map required properties
        //    //         } : null,
        //    //          DesignationId = br.DesignationId,
        //    //         Designation = br.Designation != null ? new Designation
        //    //         {
        //    //                // Map required properties
        //    //         } : null,
        //    //         Status = br.Status
        //    // }).ToList();

        //    // return result;

        //}

        public List<BonusRule> BonusRuleList()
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

                          join bn in _SD_NemoDbContext.BonusParameters
                                on br.BonusParameterId equals bn.BonusParameterId into bnGroup
                          from bn in bnGroup.DefaultIfEmpty() // Left join with BonusParameter

                          join PH in _SD_NemoDbContext.PayHeads
                              on br.PayHeadId equals PH.PayHeadId into PHGroup
                          from PH in PHGroup.DefaultIfEmpty()

                          select new BonusRule
                          {
                              Id = br.Id,
                              BonusRuleLimit = br.BonusRuleLimit,
                              EffectiveDate = br.EffectiveDate,
                              EligbiltyMaxSalaryLimit = br.EligbiltyMaxSalaryLimit,
                              MinimumWorkingDays = br.MinimumWorkingDays,
                              BonusCalculationCelling = br.BonusCalculationCelling,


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
                              PayHeadId = br.PayHeadId,
                              PayHead = PH != null ? new PayHead
                              {
                                  PayHeadId = PH.PayHeadId,
                                  PayHeadName = PH.PayHeadName
                                  // Map properties of Designation if needed
                              } : null,


                              Status = br.Status
                          }).ToList();

            return result;
        }



        public async Task<BonusRule> BonusRuleById(Guid guidBonusRuleId)
        {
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

                                join PH in _SD_NemoDbContext.PayHeads
                                on br.PayHeadId equals PH.PayHeadId into PHGroup
                                from PH in PHGroup.DefaultIfEmpty()


                                where br.Id == guidBonusRuleId // Filter by BonusRuleId

                                select new BonusRule
                                {
                                    Id = br.Id,
                                    BonusRuleLimit = br.BonusRuleLimit,
                                    EffectiveDate = br.EffectiveDate,
                                    EligbiltyMaxSalaryLimit = br.EligbiltyMaxSalaryLimit,
                                    MinimumWorkingDays = br.MinimumWorkingDays,
                                    BonusCalculationCelling = br.BonusCalculationCelling,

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

                                    PayHeadId = br.PayHeadId,
                                    PayHead = PH != null ? new PayHead
                                    {
                                        PayHeadId = PH.PayHeadId,
                                        PayHeadName = PH.PayHeadName
                                        // Map properties of Designation if needed
                                    } : null,

                                    Status = br.Status
                                }).FirstOrDefaultAsync(); // Get the first matching result

            return result;
        }







        //public async Task<BonusRule> BonusRuleById(Guid guidBonusRuleId)
        //{

        //    var bonusRule = await _SD_NemoDbContext.BonusRules
        //        .Include(B => B.CompanyBranch)
        //        .Include(D => D.Designation).Include(d => d.Department)
        //        .Include(w => w.MinimumWagesCategory)
        //    .FirstOrDefaultAsync(x => x.Id == guidBonusRuleId);
        //    return bonusRule;

        //}



        public List<BonusRule> BonusRuleCommanById(Guid guidBonusRuleId)
        {

            return _SD_NemoDbContext.BonusRules.Where(x => x.Id == guidBonusRuleId)
                 .AsNoTracking()
                   .Include(B => B.CompanyBranch)
                .Include(D => D.Designation).Include(d => d.Department)
                .Include(w => w.MinimumWagesCategory)
                .ToList();

        }

        public async Task<BonusRule> BonusRuleUpdate(BonusRule bonusRule)
        {
            _SD_NemoDbContext.Entry(bonusRule).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusRule;
        }

        public async Task<bool> DeleteBonusRule(Guid guidBonusRuleId)
        {
            var bonusRuleToDelet = await _SD_NemoDbContext.BonusRules.FirstOrDefaultAsync(x => x.Id == guidBonusRuleId);
            var result = _SD_NemoDbContext.BonusRules.Remove(bonusRuleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
