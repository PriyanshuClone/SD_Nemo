using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<Designation_DL> _logger;
        public Designation_DL(SD_NemoDbContext SD_NemoDbContext , ILogger<Designation_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext; 
            _logger = logger;
        }
        public async Task<Designation> CreateDesignation(Designation designation)
        {
            _logger.LogInformation("CreateDesignation in DAl start here..");
            var result = await _SD_NemoDbContext.AddAsync(designation);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreateDesignation in DAl end here..");

            return designation;
        }



        public List<Designation> DesignationList()
        {
            _logger.LogInformation("DesignationList in DAl start here..");

            var result = _SD_NemoDbContext;

            _logger.LogInformation("DesignationList in DAl end here..");

            return result.Designations.ToList();


        }

        public async Task<Designation> DesignationById(Guid guidDesignationId)
        {
            _logger.LogInformation("DesignationById in DAl start here..");


            var designation = await _SD_NemoDbContext.Designations.FindAsync(guidDesignationId);

            _logger.LogInformation("DesignationById in DAl end here..");

            return designation;

        }
        public async Task<Designation> DesignationUpdate(Designation designation)
        {
            _logger.LogInformation("DesignationUpdate in DAl start here..");

            _SD_NemoDbContext.Entry(designation).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DesignationUpdate in DAl end here..");

            return designation;
        }

        public async Task<bool> DeleteDesignation(Guid guidDesignationId)
        {
            _logger.LogInformation("DeleteDesignation in DAl start here..");

            var DesignationToDelet = await _SD_NemoDbContext.Designations.FirstOrDefaultAsync(x => x.Id == guidDesignationId);
            var result = _SD_NemoDbContext.Designations.Remove(DesignationToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeleteDesignation in DAl end here..");

            return true;
        }

    }
}
