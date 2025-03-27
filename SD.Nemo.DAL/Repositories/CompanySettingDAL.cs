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
    public class CompanySettingDAL : ICompanySettingDAL
    {
        private readonly ITenantDbContextFactory _context;

        public CompanySettingDAL(ITenantDbContextFactory dbContextFactory)
        {
            _context = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _context.CreateDbContext();

        public async Task<List<CompanySettings>> GetAllCompanySettingsAsync()
        {
            using var _context = GetDbContext();
            return await _context.CompanySetting.ToListAsync();
        }

        public async Task<CompanySettings> GetCompanySettingsByIdAsync(Guid CompanySettingsId)
        {
            using var _context = GetDbContext();
            return await _context.CompanySetting.FindAsync(CompanySettingsId);
        }


        public async Task<List<CompanySettings>> GetCompanySettingsByCompanyIdAsync(Guid companyId)
        {
            using var _context = GetDbContext();
            return await _context.CompanySetting
                .Where(cs => cs.CompanyId == companyId)
                .ToListAsync();
        }

        public async Task<bool> InsertCompanySettingsAsync(CompanySettings settings)
        {
            using var _context = GetDbContext();
            try
            {
                settings.CreatedAt = DateTime.UtcNow;
                await _context.CompanySetting.AddAsync(settings);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateCompanySettingsAsync(CompanySettings settings)
        {
            using var _context = GetDbContext();
            try
            {
                var existingSettings = await _context.CompanySetting.FindAsync(settings.CompanySettingsId);
                if (existingSettings == null) return false;

                existingSettings.DateFormat = settings.DateFormat;
                existingSettings.DateSeparator = settings.DateSeparator;
                existingSettings.TimeFormat = settings.TimeFormat;
                existingSettings.TimeDisplayFormat = settings.TimeDisplayFormat;
                existingSettings.Timezone = settings.Timezone;
                existingSettings.AdjustForDST = settings.AdjustForDST;
                existingSettings.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteCompanySettingsAsync(Guid CompanySettingsId)
        {
            using var _context = GetDbContext();
            try
            {
                var settings = await _context.CompanySetting.FindAsync(CompanySettingsId);
                if (settings == null) return false;

                _context.CompanySetting.Remove(settings);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}
