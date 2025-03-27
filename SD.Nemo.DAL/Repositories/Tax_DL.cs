using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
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
        private readonly ITenantDbContextFactory _dbContextFactory;
        public Tax_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<ProfessionalTax> CreateProfessionalTax(ProfessionalTax professionalTax)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(professionalTax);
            _SD_NemoDbContext.SaveChanges();
            return professionalTax;
        }

        public List<ProfessionalTax> ProfessionalTaxList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ProfessionalTaxes.ToList();
        }

        public async Task<ProfessionalTax> ProfessionalTaxById(Guid guidprofessionalTaxId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var professionalTax = await _SD_NemoDbContext.ProfessionalTaxes.FindAsync(guidprofessionalTaxId);
           
            return professionalTax;

        }
        public async Task<ProfessionalTax> ProfessionalTaxUpdate(ProfessionalTax professionalTax)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(professionalTax).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return professionalTax;
        }

        public async Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var professionalTaxToDelet = await _SD_NemoDbContext.ProfessionalTaxes.FirstOrDefaultAsync(x => x.Id == guidprofessionalTaxId);
            var result = _SD_NemoDbContext.ProfessionalTaxes.Remove(professionalTaxToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        /////..............x.....................x......................x....................x....................x.....................x

        public async Task<ProfessionalTaxSlab> CreateProfessionalTaxSlab(ProfessionalTaxSlab professionalTaxSlab)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(professionalTaxSlab);
            _SD_NemoDbContext.SaveChanges();
            return professionalTaxSlab;
        }

        public List<ProfessionalTaxSlab> ProfessionalTaxSlabList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ProfessionalTaxSlabs.ToList();
        }

        public async Task<ProfessionalTaxSlab> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var professionalTaxSlab = await _SD_NemoDbContext.ProfessionalTaxSlabs.FindAsync(guidprofessionalTaxSlabId);

            return professionalTaxSlab;

        }
        public async Task<ProfessionalTaxSlab> ProfessionalTaxSlabUpdate(ProfessionalTaxSlab professionalTaxSlab)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(professionalTaxSlab).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return professionalTaxSlab;
        }

        public async Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var professionalTaxSlabToDelet = await _SD_NemoDbContext.ProfessionalTaxSlabs.FirstOrDefaultAsync(x => x.Id == guidprofessionalTaxSlabId);
            var result = _SD_NemoDbContext.ProfessionalTaxSlabs.Remove(professionalTaxSlabToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
