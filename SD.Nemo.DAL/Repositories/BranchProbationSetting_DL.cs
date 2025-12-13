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
            if (_SD_NemoDbContext == null)
                throw new InvalidOperationException("DbContext is null. Ensure BranchProbationSetting_DL is properly registered in dependency injection.");

            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            // Ensure DepartmentId and DesignationId are null if they are Guid.Empty
            if (entity.DepartmentId == Guid.Empty)
                entity.DepartmentId = null;

            if (entity.DesignationId == Guid.Empty)
                entity.DesignationId = null;

            // Validate that CompanyBranch exists
            var companyBranchExists = await _SD_NemoDbContext.CompanyBranches
                .AnyAsync(cb => cb.Id == entity.CompanyBranchId);
            
            if (!companyBranchExists)
                throw new InvalidOperationException($"CompanyBranch with ID {entity.CompanyBranchId} does not exist.");

            // Validate DepartmentId if provided
            if (entity.DepartmentId.HasValue)
            {
                var departmentExists = await _SD_NemoDbContext.Departments
                    .AnyAsync(d => d.DepartmentId == entity.DepartmentId.Value);
                
                if (!departmentExists)
                    throw new InvalidOperationException($"Department with ID {entity.DepartmentId.Value} does not exist.");
            }

            // Validate DesignationId if provided
            if (entity.DesignationId.HasValue)
            {
                var designationExists = await _SD_NemoDbContext.Designations
                    .AnyAsync(d => d.Id == entity.DesignationId.Value);
                
                if (!designationExists)
                    throw new InvalidOperationException($"Designation with ID {entity.DesignationId.Value} does not exist.");
            }

            await _SD_NemoDbContext.BranchProbationSettings.AddAsync(entity);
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
