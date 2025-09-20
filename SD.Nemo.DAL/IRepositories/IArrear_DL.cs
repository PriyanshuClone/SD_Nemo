using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IArrear_DL
    {
        Task<ArrearMaster> CreateArrearMaster(ArrearMaster arrearMaster);
        List<ArrearMaster> ArrearMasterList();
        Task<ArrearMaster> ArrearMasterById(Guid ArrearMasterId);


        Task<ArrearMaster> ArrearMasterUpdate(ArrearMaster arrearMaster);

        Task<bool> DeleteArrearMaster(Guid ArrearMasterId);
        Task<List<EmployeeCtc>> GetFilteredEmployeeCtcs(DateTime fromDate, DateTime toDate);

        Task<List<EmployeeDataResponseDto>> GetEmployeeFullDetails(List<EmployeeRequestDto> employeeRequests);
        Task AddBulkEmployeeArrearsAsync(List<EmployeeArrear> employeeArrears);
     Task<List<EmployeeArrear>> GetEmployeeArrearsAsync(
     Guid? branchId,
     Guid? departmentId,
     Guid? designationId,
     Guid? financialYearId,
     Guid? arrearMasterId,
     DateTime? fromDate,
     DateTime? toDate);

    }
}
