using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ITranslation_DL
    {
        Task<Dictionary<string, string>> GetTranslationsAsync(string languageCode);
        Task<(Dictionary<string, string> primary, Dictionary<string, string>? secondary)> GetDualTranslationsAsync(string primaryLang, string secondaryLang);
        Task<Translation> CreateAsync(Translation translation);
        Task<Translation> UpdateAsync(Guid TranslationId, string translatedText);
        Task<bool> DeleteAsync(Guid TranslationId);
        Task<EmployeeBasicDetail?> GetEmployeeAsync(Guid employeeId);
        Task<string?> GetUserPrimaryLanguageAsync(Guid employeeId);
    }
}
