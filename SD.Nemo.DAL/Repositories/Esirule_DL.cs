using Microsoft.EntityFrameworkCore;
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
    public class Esirule_DL : IEsirule_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Esirule_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<Esirule> CreateEsirule(Esirule esirule)
        {
            var result = await _SD_NemoDbContext.AddAsync(esirule);
            _SD_NemoDbContext.SaveChanges();
            return esirule;
        }

        public List<Esirule> EsiruleList()
        {
            var result = _SD_NemoDbContext;
            return result.Esirules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).ToList();
        }

        public async Task<Esirule> EsiruleById(Guid GuidEsiruleById)
        {

            var esiruledto = await _SD_NemoDbContext.Esirules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).FirstOrDefaultAsync(x => x.Id == GuidEsiruleById); 

            return esiruledto;

        }
        public async Task<Esirule> EsiruleByUpdate(Esirule esilrule)
        {
            _SD_NemoDbContext.Entry(esilrule).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return esilrule;
        }

        public async Task<bool> DeleteEsirule(Guid GuidEsiruleById)
        {
            var esilruleToDelet = await _SD_NemoDbContext.Esirules.FirstOrDefaultAsync(x => x.Id == GuidEsiruleById);
            var result = _SD_NemoDbContext.Esirules.Remove(esilruleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
