using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IMinimumWages_DL
    {

        Task<MinimumWagesCategory> CreateMinimumWagesCategory(MinimumWagesCategory minimumWagesCategory);
        List<MinimumWagesCategory> MinimumWagesCategoryList();
        Task<MinimumWagesCategory> MinimumWagesCategoryById(Guid guidMinimumWagesCategoryById);

        Task<MinimumWagesCategory> MinimumWagesCategoryUpdate(MinimumWagesCategory minimumWagesCategory);

        Task<bool> DeleteMinimumWagesCategory(Guid guidMinimumWagesCategoryById);


        ///...............x.....................x.......................x.............................x...................................x..........................x...............................x


        Task<MinimumWages> CreateMinimumWages(MinimumWages minimumWages);
        List<MinimumWages> MinimumWagesList();
        Task<MinimumWages> MinimumWagesById(Guid guidMinimumWagesById);

        Task<MinimumWages> MinimumWagesUpdate(MinimumWages minimumWages);

        Task<bool> DeleteMinimumWages(Guid guidMinimumWagesById);


    }
}
