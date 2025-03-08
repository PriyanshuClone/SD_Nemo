using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ICompanySettingDAL
    {
        Task<List<CompanySettings>> GetAllCompanySettingsAsync();
        Task<CompanySettings> GetCompanySettingsByIdAsync(Guid CompanySettingsId);
        Task<List<CompanySettings>> GetCompanySettingsByCompanyIdAsync(Guid companyId);
        Task<bool> InsertCompanySettingsAsync(CompanySettings settings);
        Task<bool> UpdateCompanySettingsAsync(CompanySettings settings);
        Task<bool> DeleteCompanySettingsAsync(Guid CompanySettingsId);
    }
}
