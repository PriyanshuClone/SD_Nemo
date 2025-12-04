using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ILocation_DL
    {
        Task<Location> CreateLocation(Location location);
        List<Location> LocationList();

        List<Location> LocationListByTypeId(int LocationTypeId);
        List<Location> LocationListById(Guid LocationId);
        List<Location> GetAllCountry();
        List<Location> GetAllStateOfCountry(Guid ParrentLocationId);
        List<Location> GetAllCityOfCountry(Guid ParrentLocationId);
        Task<Location> UpdateLocation(Location location);





    }
}
