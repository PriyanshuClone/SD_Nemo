using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ICompanySettingsBAL
    {
        Task<List<CompanySettingsDTO>> GetAllSettingsAsync();
        Task<CompanySettingsDTO> GetSettingsByIdAsync(Guid CompanySettingsId);
        Task<List<CompanySettingsDTO>> GetSettingsByCompanyIdAsync(Guid companyId);
        Task<bool> CreateSettingsAsync(CompanySettingsDTO settingsDto);
        Task<bool> UpdateSettingsAsync(CompanySettingsDTO settingsDto);
        Task<bool> DeleteSettingsAsync(Guid CompanySettingsId);
    }
}
