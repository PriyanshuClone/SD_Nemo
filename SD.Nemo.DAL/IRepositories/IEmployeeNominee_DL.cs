using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEmployeeNominee_DL
    {
        Task<EmployeeNominee> CreateEmployeeNomineeCommon(EmployeeNominee employeeNominee);

       // EmployeeNominee...................x.................................x...............................x......................x

        Task<EmployeeNominee> CreateEmployeeNominee(EmployeeNominee employeeNominee);
        List<EmployeeNominee> EmployeeNomineeList();
        Task<EmployeeNominee> EmployeeNomineeById(Guid guidEmployeeNomineeById);

        Task<EmployeeNominee> EmployeeNomineeUpdate(EmployeeNominee employeeNominee);


        Task<List<EmployeeNominee>> EmployeeNomineeByemployeeId(Guid EmployeeId);
        Task<bool> DeleteemployeeNominee(Guid guidEmployeeNomineeById);

    }
}
