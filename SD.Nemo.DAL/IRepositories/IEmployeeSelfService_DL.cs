using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEmployeeSelfService_DL
    {

        //Task<List<EmployeeBasicDetail>> GetSelfEmployeeData(Guid EmployeeId);

        Task<EmployeeBasicDetail> GetEmployeeById(Guid employeeId);

        //Task<bool> UpdateEmployee(EmployeeBasicDetail employee);
    }
}
