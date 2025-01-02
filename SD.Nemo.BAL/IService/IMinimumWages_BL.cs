using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IMinimumWages_BL
    {


        Task<MinimumWagesCategoryResponse> CreateMinimumWagesCategory(MinimumWagesCategoryDto UserForMinimumWagesCategoryDto);

        List<MinimumWagesCategoryDto> MinimumWagesCategoryList();

        Task<MinimumWagesCategoryDto> MinimumWagesCategoryById(Guid guidMinimumWagesCategoryById);

        Task<MinimumWagesCategoryResponse> MinimumWagesCategoryUpdate(MinimumWagesCategoryDto UserForMinimumWagesCategoryDto);

        Task<bool> DeleteMinimumWagesCategory(Guid guidMinimumWagesCategoryById);





        ///MinimumWagesDto................x................................x...............................x..........................x............................x.....................x.......................x


        Task<MinimumWagesResponse> CreateMinimumWages(MinimumWagesDto UserForMiniMinimumWagesDto);

        List<MinimumWagesFieldDto> MinimumWagesList();

        Task<MinimumWagesFieldDto> MinimumWagesById(Guid guidMinimumWagesById);

        Task<MinimumWagesResponse> MinimumWagesUpdate(MinimumWagesDto UserForMiniMinimumWagesDto);

        Task<bool> DeleteMinimumWages(Guid guidMinimumWagesById);

    }
}
