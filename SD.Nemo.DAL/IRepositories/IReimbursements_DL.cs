using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IReimbursements_DL
    {
        // Reimnursements Head
        Task<ReimbursementsHead> CreateReimbursementsHead(ReimbursementsHead reimbursementsHead);

        List<ReimbursementsHead> ReimbursementsHeadList();

        Task<ReimbursementsHead> ReimbursementsHeadById(Guid GuidReimbursementsHeadId);

        Task<ReimbursementsHead> ReimbursementsHeadUpdate(ReimbursementsHead reimbursementsHead);

        Task<bool> DeleteReimbursementsHead(Guid GuidReimbursementsHeadId);

        // Employee Reimbursement

        Task<EmployeeReimbursement> CreateEmployeeReimbursement(EmployeeReimbursement employeeReimbursements);

        List<EmployeeReimbursement> EmployeeReimbursementList();

        Task<EmployeeReimbursement> EmployeeReimbursementById(Guid GuidEmployeeReimbursementsId);

        Task<EmployeeReimbursement> EmployeeReimbursementUpdate(EmployeeReimbursement employeeReimbursements);

        Task<bool> DeleteEmployeeReimbursement(Guid GuidEmployeeReimbursementsId);

        //Reimburshment Master APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x


        Task<ReimburshmentMaster> CreateReimbursementMaster(ReimburshmentMaster reimburshmentMaster);

        List<ReimburshmentMaster> ReimbursementMasterList();

        Task<ReimburshmentMaster> ReimbursementMasterById(Guid GuidReimbursementsId);

        Task<ReimburshmentMaster> ReimbursementMasterUpdate(ReimburshmentMaster reimburshmentMaster);

        Task<bool> DeleteReimbursementMaster(Guid GuidReimbursementsId);

        //Reimburshment Limit APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x


        Task<ReimburshmentLimits> CreateReimbursementLimit(ReimburshmentLimits reimburshment);

        List<ReimburshmentLimits> ReimbursementLimitList();

        Task<ReimburshmentLimits> ReimbursementLimitById(Guid GuidReimbursementsLimitId);

        Task<ReimburshmentLimits> ReimbursementLimitUpdate(ReimburshmentLimits reimburshment);

        Task<bool> DeleteReimbursementLimit(Guid GuidReimbursementsLimitId);

        //Reimburshment Limit APis Created by priyanshu on  ....................................................x...................................................x............................x


        Task<ReimbursementRequest> CreateReimbursementRequest(ReimbursementRequest reimbursementRequest);
        List<ReimbursementRequest> GetReimbursementRequest();


        List<ReimbursementRequest> ReimbursementRequestList(Guid EmployeeID);

        Task<ReimbursementRequest> ReimbursementRequestById(Guid GuidReimbursementsRequestId);

        Task<ReimbursementRequest> ReimbursementRequestUpdate(ReimbursementRequest reimbursementRequest);

        Task<bool> DeleteReimbursementRequest(Guid GuidReimbursementsRequestId);

        //Reimburshment Limit Status APis Created by priyanshu on  ....................................................x...................................................x............................x


        Task<ReimbursementRequestStatus> CreateReimbursementRequestStatus(ReimbursementRequestStatus reimbursementRequestStatus);
        Task<bool> UpdateColumnReimbursmentRequest(Guid id, string? newValue);


        List<ReimbursementRequestStatus> ReimbursementRequestStatusList();

        Task<List<ReimbursementRequest>> GetReimbursementRequestsByManagerIdAsync(Guid managerId);

        Task<List<ReimbursementRequestStatus>> GetApprovedListbyManagerId(Guid managerId);



        Task<ReimbursementRequestStatus> ReimbursementRequestStatusById(Guid ReimbursementsRequestStatusId);

        Task<ReimbursementRequestStatus> ReimbursementRequesStatustUpdate(ReimbursementRequestStatus reimbursementRequestStatus);

        Task<bool> DeleteReimbursementRequestStatus(Guid ReimbursementsRequestStatusId);

    }
}
