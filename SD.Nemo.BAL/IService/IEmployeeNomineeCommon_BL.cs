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

        //EmployeeNomineeDto..............x....................x.......................x..........................................................x..x

        Task<EmployeeNomineeResponse> CreateEmployeeNominee(EmployeeNomineeDto UserForEmployeeNominee);

        List<EmployeeNomineeFIeldResponseDto> EmployeeNomineeList();

        Task<EmployeeNomineeFIeldResponseDto> EmployeeNomineeById(Guid guidEmployeeNomineeById);

        Task<List<EmployeeNomineeFIeldResponseDto>> EmployeeNomineeByemployeeId(Guid EmployeeId);
        Task<EmployeeNomineeResponse> EmployeeNomineeUpdate(EmployeeNomineeDto UserForEmployeeNominee);

        Task<bool> DeleteemployeeNominee(Guid guidEmployeeNomineeById);


        //EmployeeNomineeTypeDto.......................x...................x............x.................x.......................x...................x

        Task<EmployeeNomineeTypeResponse> CreateEmployeeNomineeTypeDto(EmployeeNomineeTypeDto employeeNomineeTypeDto);

        List<EmployeeNomineeTypeDto> EmployeeNomineeTypeList();

        Task<EmployeeNomineeTypeDto> EmployeeNomineeTypeById(Guid guidEmployeeNomineeTypeById);

        Task<EmployeeNomineeTypeResponse> EmployeeNomineeTypeUpdate(EmployeeNomineeTypeDto employeeNomineeTypeDto);

        Task<bool> DeleteEmployeeNomineeType(Guid guidEmployeeNomineeTypeById);

    }
}
