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
    public interface IEmployeeSelfservice_BL
    {

        Task<EmployeeSelfDTO> GetEmployeeById(Guid employeeId);

        Task<bool> UpdateEmployee(UpdateEmployeeDTO model);

        Task<bool> UpdateEmployeeFamilyDetails(EmployeeFamilyUpdatedDTO model);
        Task<SalaryFieldResponseDto> GetLastSalaryWithDeductionsAsync(Guid employeeId);
        Task<SalarySummaryDto> GetSalarySummaryAsync(Guid employeeId, Guid utilityFinancialYearId);

        Task<EmployeeCtc> GetSalaryBreakupAsync(Guid employeeId);

    }
}

