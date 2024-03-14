using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ILocationType_DL
    {
        Task<LocationType> CreateLocationType(LocationType locationType);
        List<LocationType> LocationTypeList();
        Task<LocationType> LocationTypeById(Guid guidLocationTypeId);

        Task<LocationType> LocationTypeUpdate(LocationType locationType);

        Task<bool> DeleteLocationType(Guid guidLocationTypeId);
    }
}
