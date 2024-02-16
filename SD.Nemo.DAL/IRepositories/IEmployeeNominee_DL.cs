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

    }
}
