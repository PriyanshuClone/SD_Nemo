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
    public class Pfrule_DL: IPfrule_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Pfrule_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<Pfrule> CreatePfrule(Pfrule pfrule)
        {
            var result = await _SD_NemoDbContext.AddAsync(pfrule);
            _SD_NemoDbContext.SaveChanges();
            return pfrule;
        }

        public List<Pfrule> PfruleList()
        {
            var result = _SD_NemoDbContext;
            return result.Pfrules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).ToList();
        }

        public async Task<Pfrule> PfruleById(Guid GuidPfrule)
        {

            var pfrule = await _SD_NemoDbContext.Pfrules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).FirstOrDefaultAsync(x => x.Id == GuidPfrule);

            return pfrule;

        }
        public async Task<Pfrule> PfruleByUpdate(Pfrule pfrule)
        {
            _SD_NemoDbContext.Entry(pfrule).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return pfrule;
        }

        public async Task<bool> DeletePfrule(Guid GuidPfrule)
        {
            var pfruleToDelet = await _SD_NemoDbContext.Pfrules.FirstOrDefaultAsync(x => x.Id == GuidPfrule);
            var result = _SD_NemoDbContext.Pfrules.Remove(pfruleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
