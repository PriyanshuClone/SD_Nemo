using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class TranslationService_BL : ITranslationService_BL
    {
        private readonly ITranslation_DL _Translation;
        public TranslationService_BL(ITranslation_DL Translation)
        {
             _Translation = Translation;

            // Set QuestPDF license once
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async  Task<Translation> CreateTranslationAsync(Translation translation)
        {
             var data = await _Translation.CreateAsync(translation);
            return data;
        }

        public async  Task<Dictionary<string, string>> GetTranslationsAsync(string languageCode)
        {
                 var data =  await _Translation.GetTranslationsAsync(languageCode);
               return data;

        }


        public async Task<(Dictionary<string, string> primary, Dictionary<string, string>? secondary)> GetDualTranslationsAsync(string primaryLang, string secondaryLang)
        {
            var data = await _Translation.GetDualTranslationsAsync(primaryLang, secondaryLang);
            return data;    
        }

        public async Task<bool> DeleteTranslationAsync(Guid TranslationId)
        {
            var data =  await _Translation.DeleteAsync(TranslationId);
            return data;
        }

        public async Task<Translation> UpdateTranslationAsync(Guid TranslationId, string translatedText)
        {
           var data = await _Translation.UpdateAsync(TranslationId, translatedText);
            return data;
        }

        //public async Task<byte[]> GeneratePayslipAsync(Guid employeeId, int month, int year, string primaryLang, string? secondaryLang = null)
        //{
        //    var employee = await _Translation.GetEmployeeAsync(employeeId);
        //    if (employee == null)
        //        throw new KeyNotFoundException($"Employee with ID {employeeId} not found.");

        //    var (primaryTranslations, secondaryTranslations) = secondaryLang != null
        //        ? await _Translation.GetDualTranslationsAsync(primaryLang, secondaryLang)
        //        : (await _Translation.GetTranslationsAsync(primaryLang), null);

        //    var document = new PayslipDocument(employee, primaryTranslations, secondaryTranslations, month, year);
        //    return document.GeneratePdf();
        //}

        public async Task<byte[]> GeneratePayslipAsync(Guid employeeId, int month, int year, string primaryLang, string? secondaryLang = null)
        {
            var employee = await _Translation.GetEmployeeAsync(employeeId);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found.");

            // Optionally auto-detect employee's primary language
            if (string.IsNullOrEmpty(primaryLang))
                primaryLang = await _Translation.GetUserPrimaryLanguageAsync(employeeId) ?? "en";

            var (primaryTranslations, secondaryTranslations) = secondaryLang != null
                ? await _Translation.GetDualTranslationsAsync(primaryLang, secondaryLang)
                : (await _Translation.GetTranslationsAsync(primaryLang), null);

            var document = new PayslipDocument(employee, primaryTranslations, secondaryTranslations, month, year);
            return document.GeneratePdf();
        }



    }
}
