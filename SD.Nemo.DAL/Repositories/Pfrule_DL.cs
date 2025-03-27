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

        private readonly ITenantDbContextFactory _dbContextFactory;
        public Pfrule_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<Pfrule> CreatePfrule(Pfrule pfrule)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(pfrule);
            _SD_NemoDbContext.SaveChanges();
            return pfrule;
        }

        public List<Pfrule> PfruleList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.Pfrules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).ToList();
        }

        public async Task<Pfrule> PfruleById(Guid GuidPfrule)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var pfrule = await _SD_NemoDbContext.Pfrules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).FirstOrDefaultAsync(x => x.Id == GuidPfrule);

            return pfrule;

        }
        public async Task<Pfrule> PfruleByUpdate(Pfrule pfrule)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(pfrule).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return pfrule;
        }

        public async Task<bool> DeletePfrule(Guid GuidPfrule)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var pfruleToDelet = await _SD_NemoDbContext.Pfrules.FirstOrDefaultAsync(x => x.Id == GuidPfrule);
            var result = _SD_NemoDbContext.Pfrules.Remove(pfruleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
