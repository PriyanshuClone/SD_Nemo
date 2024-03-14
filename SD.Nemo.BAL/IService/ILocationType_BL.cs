using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ILocationType_BL
    {

        Task<LocationTypeResponse> CreateLocationType(LocationTypeDto UserForLocationType);

        List<LocationTypeDto> LocationTypeList();

        Task<LocationTypeDto> LocationTypeById(Guid guidLocationTypeId);

        Task<LocationTypeResponse> LocationTypeUpdate(LocationTypeDto UserForLocationType);

        Task<bool> DeleteLocationType(Guid guidLocationTypeId);


    }
}
