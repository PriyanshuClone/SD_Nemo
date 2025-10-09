using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ITranslationService_BL
    {
        Task<Dictionary<string, string>> GetTranslationsAsync(string languageCode);
        Task<(Dictionary<string, string> primary, Dictionary<string, string>? secondary)> GetDualTranslationsAsync(string primaryLang, string secondaryLang);
        Task<Translation> CreateTranslationAsync(Translation translation);
        Task<Translation> UpdateTranslationAsync(Guid TranslationId, string translatedText);
        Task<bool> DeleteTranslationAsync(Guid TranslationId);

        Task<byte[]> GeneratePayslipAsync(Guid employeeId, int month, int year, string primaryLang, string? secondaryLang = null);
    }
}
