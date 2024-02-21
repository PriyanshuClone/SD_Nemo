using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEmployeeGratuity_DL
    {
        Task<EmployeeGratuity> CreateEmployeeGratuity(EmployeeGratuity employeeGratuity);
        List<EmployeeGratuity> EmployeeGratuityList();
        Task<EmployeeGratuity> EmployeeGratuityById(Guid guidEmployeeGratuityId);

        Task<EmployeeGratuity> EmployeeGratuityUpdate(EmployeeGratuity employeeGratuity);

        Task<bool> DeleteEmployeeGratuity(Guid guidEmployeeGratuityId);
    }
}
