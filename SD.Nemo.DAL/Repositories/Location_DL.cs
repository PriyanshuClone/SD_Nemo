using Microsoft.EntityFrameworkCore;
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

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Location_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<Location> CreateLocation(Location location)
        {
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
            var result = _SD_NemoDbContext;
            return result.Locations.Include(l=>l.LocationType)
                .ToList();
        }


        public List<Location> LocationListByTypeId(int LocationTypeId)
        {
            var result = _SD_NemoDbContext.Locations.Where(x => x.LocationTypeId == LocationTypeId).ToList();
            return result;
        }

        public List<Location> LocationListById(Guid LocationId)
        {
            List<Location> result = new List<Location>();
            Guid? currentLocationId = LocationId;

            while (currentLocationId.HasValue)
            {
                var location = _SD_NemoDbContext.Locations.FirstOrDefault(x => x.Id == currentLocationId.Value);
                if (location != null)
                {
                    result.Add(location);
                    currentLocationId = location.ParentLocationId;
                }
                else
                {
                    break;
                }
            }

            return result;
        }

        public List<Location> GetAllCountry()
        {
            var result = _SD_NemoDbContext.Locations.Where(x => x.ParentLocationId == null).ToList();
            return result;
        }


        public List<Location> GetAllStateOfCountry(Guid ParrentLocationId)
        {
            var result = _SD_NemoDbContext.Locations.Where(x =>x.ParentLocationId == ParrentLocationId).ToList();
            return result;
        }


        public List<Location> GetAllCityOfCountry(Guid ParrentLocationId)
        {
            var result = _SD_NemoDbContext.Locations.Where(x =>x.ParentLocationId == ParrentLocationId).ToList();
            return result;
        }

        public async Task<Location> UpdateLocation(Location location)
        {
            try
            {
                _SD_NemoDbContext.Entry(location).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
                return location;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }




    }
}
