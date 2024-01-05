using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IEmployeeNomineeCommon_BL
    {
        Task<EmployeeNomineeResponse> CreateEmployeeNomineeCommon(EmployeeNomineeCommonDto UserForEmployeeNomineeCommon);

    }
}
