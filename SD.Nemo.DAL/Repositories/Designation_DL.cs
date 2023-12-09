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
    public class Designation_DL : IDesignation_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Designation_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext; 
        }
        public async Task<Designation> CreateDesignation(Designation designation)
        {
            var result = await _SD_NemoDbContext.AddAsync(designation);
            _SD_NemoDbContext.SaveChanges();
            return designation;
        }

        public List<Designation> DesignationList()
        {
            var result = _SD_NemoDbContext;
            return result.Designations.ToList();
        }

        public async Task<Designation> DesignationById(Guid guidDesignationId)
        {

            var designation = await _SD_NemoDbContext.Designations.FindAsync(guidDesignationId);
           
            return designation;

        }
        public async Task<Designation> DesignationUpdate(Designation designation)
        {
            _SD_NemoDbContext.Entry(designation).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return designation;
        }

        public async Task<bool> DeleteDesignation(Guid guidDesignationId)
        {
            var DesignationToDelet = await _SD_NemoDbContext.Designations.FirstOrDefaultAsync(x => x.Id == guidDesignationId);
            var result = _SD_NemoDbContext.Designations.Remove(DesignationToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
