using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IPayRoll_BL
    {
        // EmployeeEsiDetails

        Task<EmployeeEsiDetailResponseDto> CreateEmployeeEsiDetail(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail);

        List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsList();

        Task<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailId);

        Task<EmployeeEsiDetailResponseDto> EmployeeEsiDetailUpdate(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail);

        Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailId);

        // EmployeeCtc
        Task<EmployeeCtcResponseDto> CreateEmployeeCtc(EmployeeCtcRequestDto UserForEmployeeCtc);

        List<EmployeeCtcRequestDto> EmployeeCtcList();

        Task<EmployeeCtcRequestDto> EmployeeCtcById(Guid GuidEmployeeId);

        Task<EmployeeCtcResponseDto> EmployeeCtcUpdate(EmployeeCtcRequestDto UserForEmployeeCtc);

        Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId);

        // EmployeeCtcDetail

        Task<EmployeeCtcDetailResponseDto> CreateEmployeeCtcDetail(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail);

        List<EmployeeCtcDetailRequestDto> EmployeeCtcDetailList();

        Task<EmployeeCtcDetailFeildResponseDto> EmployeeCtcDetailById(Guid GuidEmployeeId);

        Task<EmployeeCtcDetailResponseDto> EmployeeCtcDetailUpdate(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail);

        Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId);

        // CtcCommon

        //Task<CtcCommonResponseDto> CreateEmployeeCtcCommon(CtcCommon UserForEmployeeCtcDetail);

        // EmployeeAllowedLeaves

        Task<EmployeeAllowedLeavesResponseDto> CreateEmployeeAllowedLeaves(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves);

        List<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesList();

        Task<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId);

        Task<EmployeeAllowedLeavesResponseDto> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves);

        Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId);

        // EmployeeLeavesTaken

        Task<EmployeeLeavesTakenResponseDto> CreateEmployeeLeavesTaken(EmployeeLeavesTakenRequestDto employeeLeavesTaken);

        List<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenList();

        Task<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenById(Guid employeeLeavesTakenId);

        Task<EmployeeLeavesTakenResponseDto> EmployeeLeavesTakenUpdate(EmployeeLeavesTakenRequestDto employeeLeavesTaken);

        Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId);
    }
}
