using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IEmployeeCommon_BL
    {

        Task<EmployeeCommonResponse> CreateEmployeeCommon(EmployeeUploadDto UserForEmployeeCommon);
        List<EmployeePersonalDetailFieldDto> EmployeeBasicDetailAndPersonalList();

        //Task<EmployeeCommonResponse> PostEmployeeBulkInsertion(EmployeeCommonDto UserForEmployeeCommon);

        Task<EmployeeContactDetailResponseDto> CreateEmployeeContactDetail(EmployeeContactDetailDto UserForEmployeeContactDetail);

        Task<List<EmployeeCommonDto>> PostEmployeeBulkInsertion(List<EmployeeCommonDto> employeeList);


        Task<List<EmployeedataDto>> GetAllEmployeeReportsAsync(Guid? companyBranchId = null);

        Task<List<EmployeeSelectResponseDto>> GetAllEmployeeBankAndStatutoryAsync();

        Task<List<string>> GetEmployeeColumnNamesAsync();
    }
}
