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
    public class Tax_DL : ITax_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Tax_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        //........................................x.............................................x......................................x........................................x........................x
        public async Task<TDSStandardDeduction> CreateTDSStandardDeduction(TDSStandardDeduction tDSStandardDeduction)
        {
            var result = await _SD_NemoDbContext.AddAsync(tDSStandardDeduction);
            _SD_NemoDbContext.SaveChanges();
            return tDSStandardDeduction;
        }

        public List<TDSStandardDeduction> TDSStandardDeductionList()
        {
            var result = _SD_NemoDbContext;
            return result.TDSStandardDeductions.ToList();
        }

        public async Task<TDSStandardDeduction> TDSStandardDeductionListById(Guid TDSStandardDeductionID)
        {

            var professionalTax = await _SD_NemoDbContext.TDSStandardDeductions.FindAsync(TDSStandardDeductionID);

            return professionalTax;

        }
        public async Task<TDSStandardDeduction> TDSStandardDeductionUpdate(TDSStandardDeduction tDSStandardDeductions)
        {
            _SD_NemoDbContext.Entry(tDSStandardDeductions).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return tDSStandardDeductions;
        }



        //........................................x.............................................x......................................x........................................x........................x

        public async Task<ProfessionalTax> CreateProfessionalTax(ProfessionalTax professionalTax)
        {
            var result = await _SD_NemoDbContext.AddAsync(professionalTax);
            _SD_NemoDbContext.SaveChanges();
            return professionalTax;
        }

        public List<ProfessionalTax> ProfessionalTaxList()
        {
            var result = _SD_NemoDbContext;
            return result.ProfessionalTaxes.ToList();
        }

        public async Task<ProfessionalTax> ProfessionalTaxById(Guid guidprofessionalTaxId)
        {

            var professionalTax = await _SD_NemoDbContext.ProfessionalTaxes.FindAsync(guidprofessionalTaxId);
           
            return professionalTax;

        }
        public async Task<ProfessionalTax> ProfessionalTaxUpdate(ProfessionalTax professionalTax)
        {
            _SD_NemoDbContext.Entry(professionalTax).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return professionalTax;
        }

        public async Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId)
        {
            var professionalTaxToDelet = await _SD_NemoDbContext.ProfessionalTaxes.FirstOrDefaultAsync(x => x.Id == guidprofessionalTaxId);
            var result = _SD_NemoDbContext.ProfessionalTaxes.Remove(professionalTaxToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        /////..............x.....................x......................x....................x....................x.....................x







        public async Task<ProfessionalTaxSlab> CreateProfessionalTaxSlab(ProfessionalTaxSlab professionalTaxSlab)
        {
            var result = await _SD_NemoDbContext.AddAsync(professionalTaxSlab);
            _SD_NemoDbContext.SaveChanges();
            return professionalTaxSlab;
        }

        public List<ProfessionalTaxSlab> ProfessionalTaxSlabList()
        {
            var result = _SD_NemoDbContext;
            return result.ProfessionalTaxSlabs.ToList();
        }

        public async Task<ProfessionalTaxSlab> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId)
        {

            var professionalTaxSlab = await _SD_NemoDbContext.ProfessionalTaxSlabs.FindAsync(guidprofessionalTaxSlabId);

            return professionalTaxSlab;

        }
        public async Task<ProfessionalTaxSlab> ProfessionalTaxSlabUpdate(ProfessionalTaxSlab professionalTaxSlab)
        {
            _SD_NemoDbContext.Entry(professionalTaxSlab).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return professionalTaxSlab;
        }

        public async Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId)
        {
            var professionalTaxSlabToDelet = await _SD_NemoDbContext.ProfessionalTaxSlabs.FirstOrDefaultAsync(x => x.Id == guidprofessionalTaxSlabId);
            var result = _SD_NemoDbContext.ProfessionalTaxSlabs.Remove(professionalTaxSlabToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




    }
}
