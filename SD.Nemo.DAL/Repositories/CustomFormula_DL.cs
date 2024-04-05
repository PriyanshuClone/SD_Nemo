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
    public class CustomFormula_DL: ICustomFormula_DL
    {


        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public CustomFormula_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<CustomFormula> CreateCustomFormula(CustomFormula customFormula)
        {
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(customFormula);
                _SD_NemoDbContext.SaveChanges();
                return customFormula;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public List<CustomFormula> CustomFormulaList()
        {
            var result = _SD_NemoDbContext;
            return result.CustomFormulas.ToList();
        }

        public async Task<CustomFormula> CustomFormulaById(Guid guidCustomFormulaId)
        {

            var CustomFormuladto = await _SD_NemoDbContext.CustomFormulas.FindAsync(guidCustomFormulaId);
          
            return CustomFormuladto;

        }
        public async Task<CustomFormula> CustomFormulaUpdate(CustomFormula customFormula)
        {
            _SD_NemoDbContext.Entry(customFormula).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return customFormula;
        }

        public async Task<bool> DeletecustomFormula(Guid guidCustomFormulaId)
        {
            var customFormulaToDelet = await _SD_NemoDbContext.CustomFormulas.FirstOrDefaultAsync(x => x.CustomFormulaId == guidCustomFormulaId);
            var result = _SD_NemoDbContext.CustomFormulas.Remove(customFormulaToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



    }
}
