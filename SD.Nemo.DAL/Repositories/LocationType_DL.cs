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
    public class LocationType_DL : ILocationType_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public LocationType_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<LocationType> CreateLocationType(LocationType locationType)
        {
            using var _SD_NemoDbContext = GetDbContext();
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(locationType);
                _SD_NemoDbContext.SaveChanges();
                return locationType;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public List<LocationType> LocationTypeList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.LocationTypes.ToList();
        }

        public async Task<LocationType> LocationTypeById(Guid guidLocationTypeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var LocationTypedto = await _SD_NemoDbContext.LocationTypes.FindAsync(guidLocationTypeId);
           
            return LocationTypedto;

        }
        public async Task<LocationType> LocationTypeUpdate(LocationType locationType)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(locationType).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return locationType;
        }

        public async Task<bool> DeleteLocationType(int guidLocationTypeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var LocationTypeToDelet = await _SD_NemoDbContext.LocationTypes.FirstOrDefaultAsync(x => x.Id == guidLocationTypeId);
            var result = _SD_NemoDbContext.LocationTypes.Remove(LocationTypeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
