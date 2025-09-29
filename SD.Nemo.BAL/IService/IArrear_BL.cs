using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IArrear_BL
    {
        Task<ArrearMasterResponseDto> CreateArrearMaster(ArrearMasterDto UserForArrearMasterDto);

        List<ArrearMasterDto> ArrearMasterList();

        Task<ArrearMasterDto> ArrearMasterById(Guid ArrearMasterId);


        Task<ArrearMasterResponseDto> ArrearMasterUpdate(ArrearMasterDto UserForArrearMasterDto);

        Task<bool> DeleteArrearMaster(Guid ArrearMasterId);
        //Task<List<EmployeeCtc>> GetFilteredEmployeeCtcs(int fromMonth, int fromYear, int toMonth, int toYear);
        Task<List<EmployeeCtcMonthListResponse>> GetEmployeeCtcMonthList(int fromMonth, int fromYear, int toMonth, int toYear);

        Task<List<EmployeeDataResponseDto>> GetEmployeeFullDetails(List<EmployeeRequestDto> employeeRequests);

        Task AddBulkEmployeeArrearsAsync(BulkEmployeeArrearDto bulkDto);

       Task<List<EmployeeArrearResponseDto>> GetEmployeeArrearsAsync(
   Guid? branchId,
   Guid? departmentId,
   Guid? designationId,
   Guid? financialYearId,
   Guid? arrearMasterId,
   DateTime? fromDate,
   DateTime? toDate);

    }
}
