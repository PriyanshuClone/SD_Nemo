using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Location_DL : ILocation_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public Location_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<Location> CreateLocation(Location location)
        {
            using var _SD_NemoDbContext = GetDbContext();
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(location);
                _SD_NemoDbContext.SaveChanges();
                return location;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public List<Location> LocationList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.Locations.ToList();
        }


        public List<Location> LocationListByTypeId(int LocationTypeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.Locations.Where(x => x.LocationTypeId == LocationTypeId).ToList();
            return result;
        }

        public List<Location> GetAllCountry()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.Locations.Where(x => x.ParentLocationId == null).ToList();
            return result;
        }


        public List<Location> GetAllStateOfCountry(Guid ParrentLocationId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.Locations.Where(x =>x.ParentLocationId == ParrentLocationId).ToList();
            return result;
        }


        public List<Location> GetAllCityOfCountry(Guid ParrentLocationId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.Locations.Where(x =>x.ParentLocationId == ParrentLocationId).ToList();
            return result;
        }

    }
}
