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
            return result.Locations.ToList();
        }

    }
}
