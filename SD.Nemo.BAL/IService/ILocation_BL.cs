using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ILocation_BL
    {
        Task<LocationResponse> CreateLocation(LocationDto UserForLocationDto);

        List<LocationResponseDto> LocationList();


        List<LocationDto> LocationListByTypeId(int LocationTypeId);
        List<LocationDto> LocationListById(Guid LocationId);
        List<LocationDto> GetAllCountry();

        List<LocationDto> GetAllStateOfCountry(Guid ParrentLocationId);

        List<LocationDto> GetAllCityOfCountry(Guid ParrentLocationId);

        Task<LocationResponse> UpdateLocation(LocationDto obj_LocationDto);



    }
}
