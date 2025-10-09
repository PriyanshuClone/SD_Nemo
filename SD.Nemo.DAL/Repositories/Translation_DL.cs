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
    public class Translation_DL : ITranslation_DL
    {
        private readonly SD_NemoDbContext _dbContext;
        public Translation_DL(SD_NemoDbContext NemoDbContext)
        {

            _dbContext = NemoDbContext;
        }

        public async  Task<Translation> CreateAsync(Translation translation)
        {
            _dbContext.Translations.Add(translation);
            await _dbContext.SaveChangesAsync();
            return translation;
        }

        public  async Task<bool> DeleteAsync(Guid TranslationId)
        {
            var translation = await _dbContext.Translations.FindAsync(TranslationId);
            if (translation == null) return false;
            _dbContext.Translations.Remove(translation);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        //public  async Task<(Dictionary<string, string> primary, Dictionary<string, string>? secondary)> GetDualTranslationsAsync(string primaryLang, string secondaryLang)
        //{
        //    var primary = await GetTranslationsAsync(primaryLang);
        //    var secondary = await GetTranslationsAsync(secondaryLang);
        //    return (primary, secondary);
        //}

        //public async Task<(Dictionary<string, string> primary, Dictionary<string, string>? secondary)>GetDualTranslationsAsync(string primaryLang, string secondaryLang)
        //{
        //    var primary = await GetTranslationsAsync(primaryLang);
        //    var secondary = await GetTranslationsAsync(secondaryLang);

        //    foreach (var key in secondary.Keys)
        //    {
        //        if (primary.ContainsKey(key))
        //            continue; 
        //    }

        //    return (primary, secondary);
        //}


        //public async Task<Dictionary<string, string>> GetTranslationsAsync(string languageCode)
        //{
        //    var translations = await _dbContext.Translations
        //        .Include(t => t.TranslationKey)
        //        .Include(t => t.Language)
        //        .Where(t => t.Language.LanguageCode == languageCode)
        //        .Select(t => new
        //        {
        //            Key = t.TranslationKey.KeyName,
        //            Value = t.TranslatedText
        //        })
        //        .ToListAsync();

        //    var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        //    foreach (var t in translations)
        //    {
        //        if (!result.ContainsKey(t.Key))
        //            result[t.Key] = t.Value;
        //    }

        //    return result;
        //}



        public async Task<(Dictionary<string, string> primary, Dictionary<string, string>? secondary)> GetDualTranslationsAsync(string primaryLang, string secondaryLang)
        {
            var primary = await GetTranslationsAsync(primaryLang);
            var secondary = await GetTranslationsAsync(secondaryLang);

            var combinedSecondary = new Dictionary<string, string>();
            foreach (var kv in secondary)
            {
                if (!primary.ContainsKey(kv.Key))
                    combinedSecondary[kv.Key] = kv.Value;
                else
                    combinedSecondary[kv.Key] = kv.Value; 
            }

            return (primary, combinedSecondary.Count > 0 ? combinedSecondary : null);
        }

        public async Task<Dictionary<string, string>> GetTranslationsAsync(string languageCode)
        {
            var translations = await _dbContext.Translations
                .Include(t => t.TranslationKey)
                .Include(t => t.Language)
                .Where(t => t.Language.LanguageCode == languageCode && t.Language.IsActive)
                .Select(t => new { Key = t.TranslationKey.KeyName, Value = t.TranslatedText })
                .ToListAsync();

            return translations.ToDictionary(t => t.Key, t => t.Value, StringComparer.OrdinalIgnoreCase);
        }





        //public async Task<Dictionary<string, string>> GetTranslationsAsync(string languageCode)
        //{
        //    var data =  await _dbContext.Translations
        //                .Include(t => t.TranslationKey)
        //                .Include(t => t.Language)
        //                .Where(t => t.Language.LanguageCode == languageCode)
        //                .ToDictionaryAsync(t => t.TranslationKey.KeyName, t => t.TranslatedText);
        //    return data;
        //}

        public async  Task<Translation> UpdateAsync(Guid TranslationId, string translatedText)
        {
            var translation = await _dbContext.Translations.FindAsync(TranslationId);
            if (translation == null) throw new Exception("Translation not found");
            translation.TranslatedText = translatedText;
            await _dbContext.SaveChangesAsync();
            return translation;
        }


        public async Task<EmployeeBasicDetail?> GetEmployeeAsync(Guid employeeId)
        {
            return await _dbContext.EmployeeBasicDetails
                .Include(e => e.Designation)
                .Include(e => e.Department)
                .Include(e => e.Company)
                .Include(e => e.CompanyBranch)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

        }

        public async Task<string?> GetUserPrimaryLanguageAsync(Guid employeeId)
        {
            var userPref = await _dbContext.UserLanguagePreferences
                                           .Include(u => u.PrimaryLanguage)
                                           .FirstOrDefaultAsync(u => u.EmployeeId == employeeId);

            return userPref?.PrimaryLanguage?.LanguageCode; 
        }


    }
}
