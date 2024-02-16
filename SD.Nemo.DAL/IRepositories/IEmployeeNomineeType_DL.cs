using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEmployeeNomineeType_DL
    {
        Task<EmployeeNomineeType> CreateEmployeeNomineeCommon(EmployeeNomineeType employeeNomineeType);

    }
}
