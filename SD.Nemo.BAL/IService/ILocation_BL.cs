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

        List<LocationDto> LocationList();


        List<LocationDto> LocationByList(Guid LocationTypeId);

    }
}
