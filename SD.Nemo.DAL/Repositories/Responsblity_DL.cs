using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Responsblity_DL : IResponsblity_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Responsblity_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<ResponsiblityMaster> CreateResponsblity(ResponsiblityMaster responsiblityMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(responsiblityMaster);
            _SD_NemoDbContext.SaveChanges();
            return responsiblityMaster;
        }

        public List<ResponsiblityMaster> ResponsblityList()
        {
            var result = _SD_NemoDbContext;
            return result.ResponsiblityMasters
                .ToList();
        }

        public async Task<ResponsiblityMaster> ResponsblityById(Guid ResponsiblityMasterID)
        {

            var bonus = await _SD_NemoDbContext.ResponsiblityMasters
                               .FirstOrDefaultAsync(x => x.ResponsiblityMasterID == ResponsiblityMasterID);
            return bonus;

        }
        public async Task<ResponsiblityMaster> ResponsblityUpdate(ResponsiblityMaster responsiblityMaster)
        {
            _SD_NemoDbContext.Entry(responsiblityMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return responsiblityMaster;
        }

        public async Task<bool> DeleteResponsblity(Guid ResponsiblityMasterID)
        {
            var bonusToDelet = await _SD_NemoDbContext.ResponsiblityMasters.FirstOrDefaultAsync(x => x.ResponsiblityMasterID == ResponsiblityMasterID);
            var result = _SD_NemoDbContext.ResponsiblityMasters.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //................................x...................................................x................................................x...............................................x
        public async Task<ResponsiblityArchMapping> CreateResponsiblityArchMapping(ResponsiblityArchMapping responsiblityMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(responsiblityMaster);
            _SD_NemoDbContext.SaveChanges();
            return responsiblityMaster;
        }

        public List<ResponsiblityArchMapping> ResponsiblityArchMappingList()
        {
            var result = _SD_NemoDbContext;
            return result.ResponsiblityArchMappings
                .ToList();
        }

        public async Task<ResponsiblityArchMapping> ResponsiblityArchMappingById(Guid ResponsiblityArchMappingID)
        {

            var bonus = await _SD_NemoDbContext.ResponsiblityArchMappings
                               .FirstOrDefaultAsync(x => x.ResponsiblityArchMappingID == ResponsiblityArchMappingID);
            return bonus;

        }
        public async Task<ResponsiblityArchMapping> ResponsiblityArchMappingUpdate(ResponsiblityArchMapping responsiblityMaster)
        {
            _SD_NemoDbContext.Entry(responsiblityMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return responsiblityMaster;
        }

        public async Task<bool> DeleteResponsiblityArchMapping(Guid ResponsiblityArchMappingID)
        {
            var ResponsiblityArchMappingToDelet = await _SD_NemoDbContext.ResponsiblityArchMappings.FirstOrDefaultAsync(x => x.ResponsiblityArchMappingID == ResponsiblityArchMappingID);
            var result = _SD_NemoDbContext.ResponsiblityArchMappings.Remove(ResponsiblityArchMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //................................x...................................................x................................................x...............................................x
        public async Task<EmployeeResponsblityMapping> CreateEmployeeResponsblityMapping(EmployeeResponsblityMapping responsiblityMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(responsiblityMaster);
            _SD_NemoDbContext.SaveChanges();
            return responsiblityMaster;
        }

        public List<EmployeeResponsblityMapping> EmployeeResponsblityMappingList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeResponsblityMappings
                .ToList();
        }

        public async Task<EmployeeResponsblityMapping> EmployeeResponsblityMappingById(Guid EmployeeResponsblityMappingID)
        {

            var bonus = await _SD_NemoDbContext.EmployeeResponsblityMappings
                               .FirstOrDefaultAsync(x => x.EmployeeResponsblityMappingID == EmployeeResponsblityMappingID);
            return bonus;

        }
        public async Task<EmployeeResponsblityMapping> EmployeeResponsblityMappingUpdate(EmployeeResponsblityMapping responsiblityMaster)
        {
            _SD_NemoDbContext.Entry(responsiblityMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return responsiblityMaster;
        }

        public async Task<bool> DeleteEmployeeResponsblityMapping(Guid EmployeeResponsblityMappingID)
        {
            var ResponsiblityArchMappingToDelet = await _SD_NemoDbContext.EmployeeResponsblityMappings.FirstOrDefaultAsync(x => x.EmployeeResponsblityMappingID == EmployeeResponsblityMappingID);
            var result = _SD_NemoDbContext.EmployeeResponsblityMappings.Remove(ResponsiblityArchMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
