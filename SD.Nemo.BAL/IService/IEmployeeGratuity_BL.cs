using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IEmployeeGratuity_BL
    {

        Task<EmployeeGratuityResponse> CreateEmployeeGratuity(EmployeeGratuityDto UserForEmployeeGratuity);

        List<EmployeeGratuityDto> EmployeeGratuityList();

        Task<EmployeeGratuityDto> EmployeeGratuityById(Guid guidEmployeeGratuityId);

        Task<EmployeeGratuityResponse> EmployeeGratuityUpdate(EmployeeGratuityDto UserForEmployeeGratuity);

        Task<bool> DeleteEmployeeGratuity(Guid guidEmployeeGratuityId);

    }
}
