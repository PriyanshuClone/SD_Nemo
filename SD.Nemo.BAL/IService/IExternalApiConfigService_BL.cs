using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.DtoModels.ApiSettings;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IExternalApiConfigService_BL
    {
        Task<ApiSetting?> GetConfigAsync(int name);
        Task AddConfigAsync(ExternalApiConfigDto config);
        Task UpdateConfigAsync(ExternalApiConfigDto configDto);
        Task DeleteConfigAsync(Guid id);
    }
}
