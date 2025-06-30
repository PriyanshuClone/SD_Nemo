using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IReimbursements_BL
    {
        // Reimbursements Head
        Task<ReimbursementsHeadResponseDto> CreateReimbursementsHead(ReimbursementsHeadRequestDto UserForReimbursementsHead);

        List<ReimbursementsHeadRequestDto> ReimbursementsHeadList();

        Task<ReimbursementsHeadRequestDto> ReimbursementsHeadById(Guid GuidReimbursementsHeadId);

        Task<ReimbursementsHeadResponseDto> ReimbursementsHeadUpdate(ReimbursementsHeadRequestDto UserForReimbursementsHead);

        Task<bool> DeleteReimbursementsHead(Guid GuidReimbursementsHeadId);

        // Employee Reimbursement

        Task<EmployeeReimbursementResponseDto> CreateEmployeeReimbursement(EmployeeReimbursementRequestDto UserForEmployeeReimbursement);

        List<EmployeeReimbursementRequestDto> EmployeeReimbursementList();

        Task<EmployeeReimbursementRequestDto> EmployeeReimbursementById(Guid GuidEmployeeReimbursementsId);

        Task<EmployeeReimbursementResponseDto> EmployeeReimbursementUpdate(EmployeeReimbursementRequestDto UserForEmployeeReimbursement);

        Task<bool> DeleteEmployeeReimbursement(Guid GuidEmployeeReimbursementsId);

        //Reimburshment Master APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x


        Task<EmployeeReimbursementResponseDto> CreateReimbursementMaster(ReimburshmentMasterDto reimburshmentMasterDto);

        List<ReimburshmentMasterDto> ReimbursementMasterList();

        Task<ReimburshmentMasterDto> ReimbursementMasterById(Guid GuidReimbursementsId);

        Task<EmployeeReimbursementResponseDto> ReimbursementMasterUpdate(ReimburshmentMasterDto reimburshmentMasterDto);

        Task<bool> DeleteReimbursementMaster(Guid GuidReimbursementsId);

        //Reimburshment Limit APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x


        Task<EmployeeReimbursementResponseDto> CreateReimbursementLimit(ReimburshmentLimitsDto reimburshmentLimitsDto);

        List<ReimburshmentLimitsFieldDto> ReimbursementLimitList();

        Task<ReimburshmentLimitsFieldDto> ReimbursementLimitById(Guid GuidReimbursementsLimitId);

        //Task<EmployeeReimbursementResponseDto> ReimbursementLimitUpdate(ReimburshmentLimitsDto reimburshmentLimitsDto);
        Task<EmployeeReimbursementResponseDto> ReimbursementLimitUpdate(ReimburshmentLimitsupdateDto UserForReimbursement);

        Task<bool> DeleteReimbursementLimit(Guid GuidReimbursementsLimitId);



        //Reimburshment Request APis Created by priyanshu on  ....................................................x...................................................x............................x


        Task<EmployeeReimbursementResponseDto> CreateReimbursementRequest(ReimbursementRequestDto reimburshmentLimitsDto);
        List<ReimbursementRequestFieldDto> GetReimbursementRequest();

        List<ReimbursementRequestFieldDto> ReimbursementRequestList(Guid EmployeeID);

        Task<ReimbursementRequestFieldDto> ReimbursementRequestById(Guid GuidReimbursementsRequestId);

        Task<EmployeeReimbursementResponseDto> ReimbursementRequestUpdate(ReimbursementRequestDto reimburshmentLimitsDto);

        Task<bool> DeleteReimbursementRequest(Guid GuidReimbursementsRequestId);

        //Reimburshment Request Status APis Created by priyanshu on  ....................................................x...................................................x............................x


        Task<EmployeeReimbursementResponseDto> CreateReimbursementRequestStatus(ReimbursementRequestStatusDto reimburshmentLimitsDto);

        List<ReimbursementRequestStatusDto> ReimbursementRequestStatusList();
        Task<List<ReimbursementRequestFieldDto>> GetReimbursementRequestsByManagerIdAsync(Guid managerId);

        Task<List<ReimbursementRequestStatusFieldDto>> GetApprovedListbyManagerId(Guid managerId);

        Task<ReimbursementRequestStatusDto> ReimbursementRequestStatusById(Guid ReimbursementsRequestStatusId);

        Task<EmployeeReimbursementResponseDto> ReimbursementRequesStatustUpdate(ReimbursementRequestStatusDto reimburshmentLimitsDto);

        Task<bool> DeleteReimbursementRequestStatus(Guid ReimbursementsRequestStatusId);


    }
}