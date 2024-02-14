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
    public class LabourWelfare_DL : ILabourWelfare_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public LabourWelfare_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<LabourWelfare> CreateLabourWelfare(LabourWelfare labourWelfare)
        {
            var result = await _SD_NemoDbContext.AddAsync(labourWelfare);
            _SD_NemoDbContext.SaveChanges();
            return labourWelfare;
        }

        public List<LabourWelfare> LabourWelfareList()
        {
            var result = _SD_NemoDbContext;
            return result.LabourWelfares.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).ToList();
        }

        public async Task<LabourWelfare> LabourWelfareById(Guid guidLabourWelfareId)
        {

            var labourWelfare = await _SD_NemoDbContext.LabourWelfares.FindAsync(guidLabourWelfareId);
          
            return labourWelfare;

        }
        public async Task<LabourWelfare> LabourWelfareUpdate(LabourWelfare labourWelfare)
        {
            _SD_NemoDbContext.Entry(labourWelfare).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return labourWelfare;
        }

        public async Task<bool> DeleteLabourWelfare(Guid guidLabourWelfareId)
        {
            var LabourWelfareToDelet = await _SD_NemoDbContext.LabourWelfares.FirstOrDefaultAsync(x => x.Id == guidLabourWelfareId);
            var result = _SD_NemoDbContext.LabourWelfares.Remove(LabourWelfareToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
