using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class BranchProbationSetting_DL: IBranchProbationSetting_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public BranchProbationSetting_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public async Task<IEnumerable<BranchProbationSetting>> GetAllBranchProbationSettingAsync()
        {
            return await _SD_NemoDbContext.BranchProbationSettings
                   .Include(x => x.CompanyBranch)
                   .Include(x => x.Department)
                   .Include(x => x.Designation)
                   .ToListAsync();
        }

        public async Task<BranchProbationSetting?> GetBranchProbationSettingByIdAsync(Guid id)
        {
            return await _SD_NemoDbContext.BranchProbationSettings
                   .Include(x => x.CompanyBranch)
                   .Include(x => x.Department)
                   .Include(x => x.Designation)
                   .FirstOrDefaultAsync(x => x.BranchProbationSettingId == id);
        }

        public async Task<BranchProbationSetting?> GetBranchProbationSettingByCompanyBranchIdAsync(Guid companyBranchId, Guid? departmentId = null, Guid? designationId = null)
        {
            var query = _SD_NemoDbContext.BranchProbationSettings
                .Include(x => x.CompanyBranch)
                .Include(x => x.Department)
                .Include(x => x.Designation)
                .Where(x => x.CompanyBranchId == companyBranchId && x.Status == 1);

            // First try to find specific match with department and designation
            if (departmentId.HasValue && designationId.HasValue)
            {
                var specificMatch = await query
                    .Where(x => x.DepartmentId == departmentId && x.DesignationId == designationId)
                    .FirstOrDefaultAsync();
                if (specificMatch != null) return specificMatch;
            }

            // Try department match
            if (departmentId.HasValue)
            {
                var deptMatch = await query
                    .Where(x => x.DepartmentId == departmentId && x.DesignationId == null)
                    .FirstOrDefaultAsync();
                if (deptMatch != null) return deptMatch;
            }

            // Try designation match
            if (designationId.HasValue)
            {
                var desigMatch = await query
                    .Where(x => x.DesignationId == designationId && x.DepartmentId == null)
                    .FirstOrDefaultAsync();
                if (desigMatch != null) return desigMatch;
            }

            // Return branch-level default (no department or designation specified)
            return await query
                .Where(x => x.DepartmentId == null && x.DesignationId == null)
                .FirstOrDefaultAsync();
        }

        public async Task<BranchProbationSetting> AddBranchProbationSettingAsync(BranchProbationSetting entity)
        {
            _SD_NemoDbContext.BranchProbationSettings.Add(entity);
            await _SD_NemoDbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<BranchProbationSetting> UpdateBranchProbationSettingAsync(BranchProbationSetting entity)
        {
            _SD_NemoDbContext.BranchProbationSettings.Update(entity);
            await _SD_NemoDbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteBranchProbationSettingAsync(Guid id)
        {
            var entity = await _SD_NemoDbContext.BranchProbationSettings.FindAsync(id);
            if (entity == null) return false;

            _SD_NemoDbContext.BranchProbationSettings.Remove(entity);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
