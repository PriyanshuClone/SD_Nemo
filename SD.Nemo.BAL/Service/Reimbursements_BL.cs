using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Reimbursements_BL : IReimbursements_BL
    {
        public readonly IReimbursements_DL _reimbursements_DL;
        public readonly IMapper _mapper;

        public Reimbursements_BL(IReimbursements_DL reimbursements_DL, IMapper mapper)
        {
            _reimbursements_DL = reimbursements_DL;
            _mapper = mapper;
        }

        // Reimbursements Head
        public async Task<ReimbursementsHeadResponseDto> CreateReimbursementsHead(ReimbursementsHeadRequestDto UserForReimbursementsHead)
        {
            var tblReimbursementsHead = _mapper.Map<ReimbursementsHead>(UserForReimbursementsHead);
            var result = await _reimbursements_DL.CreateReimbursementsHead(tblReimbursementsHead);
            ReimbursementsHeadResponseDto reimbursementsHeadResponseDto = new ReimbursementsHeadResponseDto();
            if (result != null)
            {
                reimbursementsHeadResponseDto.IsSuccessfulReimbursementsHead = true;
            }
            else
            {
                reimbursementsHeadResponseDto.Errors = new List<string>();
            }
            return reimbursementsHeadResponseDto;
        }

        public List<ReimbursementsHeadRequestDto> ReimbursementsHeadList()
        {
            List<ReimbursementsHead> ReimbursementsHeadfromdb = _reimbursements_DL.ReimbursementsHeadList();
            List<ReimbursementsHeadRequestDto> reimbursementsHeadRequestDto = _mapper.Map<List<ReimbursementsHeadRequestDto>>(ReimbursementsHeadfromdb);
            return reimbursementsHeadRequestDto;
        }


        public async Task<ReimbursementsHeadRequestDto> ReimbursementsHeadById(Guid GuidReimbursementsHeadId)
        {
            var ReimbursementsHeadrequest = await _reimbursements_DL.ReimbursementsHeadById(GuidReimbursementsHeadId);
            ReimbursementsHeadRequestDto reimbursementsHeadRequestDto = _mapper.Map<ReimbursementsHeadRequestDto>(ReimbursementsHeadrequest);
            return reimbursementsHeadRequestDto;
        }

        public async Task<ReimbursementsHeadResponseDto> ReimbursementsHeadUpdate(ReimbursementsHeadRequestDto UserForReimbursementsHead)
        {
            ReimbursementsHead reimbursementsHead = _mapper.Map<ReimbursementsHead>(UserForReimbursementsHead);

            var result = await _reimbursements_DL.ReimbursementsHeadUpdate(reimbursementsHead);
            ReimbursementsHeadResponseDto reimbursementsHeadResponseDto = new ReimbursementsHeadResponseDto();
            if (result != null)
            {
                reimbursementsHeadResponseDto.IsSuccessfulReimbursementsHead = true;
            }
            else
            {
                reimbursementsHeadResponseDto.Errors = new List<string>();
            }
            return reimbursementsHeadResponseDto;
        }

        public async Task<bool> DeleteReimbursementsHead(Guid GuidReimbursementsHeadId)
        {
            var EmployeeToDelete = await _reimbursements_DL.DeleteReimbursementsHead(GuidReimbursementsHeadId);
            return EmployeeToDelete != null;
        }

        // Employee Reimbursement

        public async Task<EmployeeReimbursementResponseDto> CreateEmployeeReimbursement(EmployeeReimbursementRequestDto UserForEmployeeReimbursement)
        {
            var tblEmployeeReimbursement = _mapper.Map<EmployeeReimbursement>(UserForEmployeeReimbursement);
            var result = await _reimbursements_DL.CreateEmployeeReimbursement(tblEmployeeReimbursement);
            EmployeeReimbursementResponseDto tblemployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblemployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblemployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblemployeeReimbursementResponseDto;
        }

        public List<EmployeeReimbursementRequestDto> EmployeeReimbursementList()
        {
            List<EmployeeReimbursement> EmployeeReimbursementfromdb = _reimbursements_DL.EmployeeReimbursementList();
            List<EmployeeReimbursementRequestDto> employeeReimbursementRequestDto = _mapper.Map<List<EmployeeReimbursementRequestDto>>(EmployeeReimbursementfromdb);
            return employeeReimbursementRequestDto;
        }

        public async Task<EmployeeReimbursementRequestDto> EmployeeReimbursementById(Guid GuidEmployeeReimbursementsId)
        {
            var employeeReimbursement = await _reimbursements_DL.EmployeeReimbursementById(GuidEmployeeReimbursementsId);
            EmployeeReimbursementRequestDto tblEmployeeReimbursementRequestDto = _mapper.Map<EmployeeReimbursementRequestDto>(employeeReimbursement);
            return tblEmployeeReimbursementRequestDto;
        }

        public async Task<EmployeeReimbursementResponseDto> EmployeeReimbursementUpdate(EmployeeReimbursementRequestDto UserForEmployeeReimbursement)
        {
            EmployeeReimbursement employeeReimbursement = _mapper.Map<EmployeeReimbursement>(UserForEmployeeReimbursement);

            var result = await _reimbursements_DL.EmployeeReimbursementUpdate(employeeReimbursement);
            EmployeeReimbursementResponseDto tblEmployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblEmployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblEmployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblEmployeeReimbursementResponseDto;
        }

        public async Task<bool> DeleteEmployeeReimbursement(Guid GuidEmployeeReimbursementsId)
        {
            var EmployeeReimbursementToDelete = await _reimbursements_DL.DeleteEmployeeReimbursement(GuidEmployeeReimbursementsId);
            return EmployeeReimbursementToDelete != null;
        }


        //Reimburshment Master APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x

        public async Task<EmployeeReimbursementResponseDto> CreateReimbursementMaster(ReimburshmentMasterDto UserForReimbursement)
        {
            var tblReimbursement = _mapper.Map<ReimburshmentMaster>(UserForReimbursement);
            var result = await _reimbursements_DL.CreateReimbursementMaster(tblReimbursement);
            EmployeeReimbursementResponseDto tblemployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblemployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblemployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblemployeeReimbursementResponseDto;
        }

        public List<ReimburshmentMasterDto> ReimbursementMasterList()
        {
            List<ReimburshmentMaster> EmployeeReimbursementfromdb = _reimbursements_DL.ReimbursementMasterList();
            List<ReimburshmentMasterDto> reimburshmentMasterDtos = _mapper.Map<List<ReimburshmentMasterDto>>(EmployeeReimbursementfromdb);
            return reimburshmentMasterDtos;
        }

        public async Task<ReimburshmentMasterDto> ReimbursementMasterById(Guid GuidReimbursementsId)
        {
            var employeeReimbursement = await _reimbursements_DL.ReimbursementMasterById(GuidReimbursementsId);
            ReimburshmentMasterDto reimburshmentMasterDto = _mapper.Map<ReimburshmentMasterDto>(employeeReimbursement);
            return reimburshmentMasterDto;
        }

        public async Task<EmployeeReimbursementResponseDto> ReimbursementMasterUpdate(ReimburshmentMasterDto UserForReimbursement)
        {
            ReimburshmentMaster reimburshmentMaster = _mapper.Map<ReimburshmentMaster>(UserForReimbursement);

            var result = await _reimbursements_DL.ReimbursementMasterUpdate(reimburshmentMaster);
            EmployeeReimbursementResponseDto tblEmployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblEmployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblEmployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblEmployeeReimbursementResponseDto;
        }

        public async Task<bool> DeleteReimbursementMaster(Guid GuidReimbursementsId)
        {
            var ReimbursementToDelete = await _reimbursements_DL.DeleteReimbursementMaster(GuidReimbursementsId);
            return ReimbursementToDelete != null;
        }


        //Reimburshment Limit APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x

        //public async Task<EmployeeReimbursementResponseDto> CreateReimbursementLimit(ReimburshmentLimitsDto UserForReimbursement)
        //{
        //    var tblReimbursement = _mapper.Map<ReimburshmentLimits>(UserForReimbursement);
        //    var result = await _reimbursements_DL.CreateReimbursementLimit(tblReimbursement);
        //    EmployeeReimbursementResponseDto tblemployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
        //    if (result != null)
        //    {
        //        tblemployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
        //    }
        //    else
        //    {
        //        tblemployeeReimbursementResponseDto.Errors = new List<string>();
        //    }
        //    return tblemployeeReimbursementResponseDto;
        //}


        public async Task<EmployeeReimbursementResponseDto> CreateReimbursementLimit(ReimburshmentLimitsDto userForReimbursement)
        {
            var response = new EmployeeReimbursementResponseDto();
            response.Errors = new List<string>();
            response.IsSuccessfulTblEmployeeReimbursement = true;

            foreach (var designationId in userForReimbursement.DesignationId)
            {
                var reimbursement = new ReimburshmentLimits
                {
                    ReimburshmentLimitsId = Guid.NewGuid(), 
                    LimitAmmount = userForReimbursement.LimitAmmount,
                    DesignationId = designationId,
                    ReimburshmentMasterId = userForReimbursement.ReimburshmentMasterId,
                    Status = userForReimbursement.Status
                };

                var result = await _reimbursements_DL.CreateReimbursementLimit(reimbursement);

                if (result == null)
                {
                    response.IsSuccessfulTblEmployeeReimbursement = false;
                }
            }

            return response;
        }




        public List<ReimburshmentLimitsFieldDto> ReimbursementLimitList()
        {
            List<ReimburshmentLimits> EmployeeReimbursementfromdb = _reimbursements_DL.ReimbursementLimitList();
            List<ReimburshmentLimitsFieldDto> reimburshmentLimitsFieldDtos = _mapper.Map<List<ReimburshmentLimitsFieldDto>>(EmployeeReimbursementfromdb);
            return reimburshmentLimitsFieldDtos;
        }

        //public List<ReimburshmentLimitsFieldDto> ReimbursementLimitList()
        //{
        //    var data = _reimbursements_DL.ReimbursementLimitList(); 

        //    var grouped = data
        //        .GroupBy(x => new
        //        {
        //            x.ReimburshmentLimitsId,
        //            x.LimitAmmount,
        //            x.ReimburshmentMasterId,
        //            x.Status
        //        })
        //        .Select(g => new ReimburshmentLimitsFieldDto
        //        {
        //            ReimburshmentLimitsId = g.Key.ReimburshmentLimitsId,
        //            LimitAmmount = g.Key.LimitAmmount,
        //            ReimburshmentMasterId = g.Key.ReimburshmentMasterId,
        //            Status = g.Key.Status,

        //            DesignationId = g.Select(x => x.DesignationId).Distinct().ToList(),
        //            DesignationNames = g.Select(x => x.Designation.DesignationName).Distinct().ToList()
        //        })
        //        .ToList();

        //    return grouped;
        //}


        public async Task<ReimburshmentLimitsFieldDto> ReimbursementLimitById(Guid GuidReimbursementsLimitId)
        {
            var employeeReimbursement = await _reimbursements_DL.ReimbursementLimitById(GuidReimbursementsLimitId);
            ReimburshmentLimitsFieldDto reimburshmentLimitsFieldDto = _mapper.Map<ReimburshmentLimitsFieldDto>(employeeReimbursement);
            return reimburshmentLimitsFieldDto   ;
        }



        public async Task<EmployeeReimbursementResponseDto> ReimbursementLimitUpdate(ReimburshmentLimitsupdateDto UserForReimbursement)
        {
            ReimburshmentLimits reimburshmentMaster = _mapper.Map<ReimburshmentLimits>(UserForReimbursement);

            var result = await _reimbursements_DL.ReimbursementLimitUpdate(reimburshmentMaster);
            EmployeeReimbursementResponseDto tblEmployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblEmployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblEmployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblEmployeeReimbursementResponseDto;
        }




        public async Task<bool> DeleteReimbursementLimit(Guid GuidReimbursementsLimitId)
        {
            var ReimbursementToDelete = await _reimbursements_DL.DeleteReimbursementLimit(GuidReimbursementsLimitId);
            return ReimbursementToDelete != null;
        }



        //Reimburshment Request APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x

        public async Task<EmployeeReimbursementResponseDto> CreateReimbursementRequest(ReimbursementRequestDto UserForReimbursement)
        {
            Log.Information("Entering CreateReimbursementRequest in Business Layer with data: {@ReimbursementRequestDto}", UserForReimbursement);
            var tblReimbursement = _mapper.Map<ReimbursementRequest>(UserForReimbursement);
            Log.Information("Entering _reimbursements_DL.CreateReimbursementRequest:{tblReimbursement}", UserForReimbursement);
            var result = await _reimbursements_DL.CreateReimbursementRequest(tblReimbursement);
            EmployeeReimbursementResponseDto tblemployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                Log.Information("Successfully created reimbursement request in Data Layer: {@tblReimbursement}", tblReimbursement);
                tblemployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                Log.Error("Failed to create reimbursement request in Data Layer. Input: {@tblReimbursement}", tblReimbursement);
                tblemployeeReimbursementResponseDto.Errors = new List<string>();
            }
            Log.Information("Exiting  CreateReimbursementRequest in Business Layer with data: {@ReimbursementRequestDto}", UserForReimbursement);
            return tblemployeeReimbursementResponseDto;
        }



        public List<ReimbursementRequestFieldDto> ReimbursementRequestList(Guid EmployeeID)
        {
            List<ReimbursementRequest> EmployeeReimbursementfromdb = _reimbursements_DL.ReimbursementRequestList(EmployeeID);
            List<ReimbursementRequestFieldDto> reimbursementRequestDtos = _mapper.Map<List<ReimbursementRequestFieldDto>>(EmployeeReimbursementfromdb);
            return reimbursementRequestDtos;
        }

        public List<ReimbursementRequestFieldDto> GetReimbursementRequest()
        {
            List<ReimbursementRequest> EmployeeReimbursementfromdb = _reimbursements_DL.GetReimbursementRequest();
            List<ReimbursementRequestFieldDto> reimbursementRequestDtos = _mapper.Map<List<ReimbursementRequestFieldDto>>(EmployeeReimbursementfromdb);
            return reimbursementRequestDtos;
        }

        public async Task<ReimbursementRequestFieldDto> ReimbursementRequestById(Guid GuidReimbursementsRequestId)
        {
            var employeeReimbursement = await _reimbursements_DL.ReimbursementRequestById(GuidReimbursementsRequestId);
            ReimbursementRequestFieldDto reimbursementRequestDto = _mapper.Map<ReimbursementRequestFieldDto>(employeeReimbursement);
            return reimbursementRequestDto;
        }

        public async Task<EmployeeReimbursementResponseDto> ReimbursementRequestUpdate(ReimbursementRequestDto UserForReimbursement)
        {
            ReimbursementRequest reimburshmentMaster = _mapper.Map<ReimbursementRequest>(UserForReimbursement);

            var result = await _reimbursements_DL.ReimbursementRequestUpdate(reimburshmentMaster);
            EmployeeReimbursementResponseDto tblEmployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblEmployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblEmployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblEmployeeReimbursementResponseDto;
        }

        public async Task<bool> DeleteReimbursementRequest(Guid GuidReimbursementsRequestId)
        {
            var ReimbursementToDelete = await _reimbursements_DL.DeleteReimbursementRequest(GuidReimbursementsRequestId);
            return ReimbursementToDelete != null;
        }




        //Reimburshment Request Status APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x

        public async Task<EmployeeReimbursementResponseDto> CreateReimbursementRequestStatus(ReimbursementRequestStatusDto UserForReimbursementStatus)
        {
            var tblReimbursementStatus = _mapper.Map<ReimbursementRequestStatus>(UserForReimbursementStatus);
            var NewValue =  tblReimbursementStatus.RequestStatus;
            var resultUpdateBalanceInLoanPayment = await _reimbursements_DL.UpdateColumnReimbursmentRequest(tblReimbursementStatus.ReimbursementRequestId, NewValue);

            var result = await _reimbursements_DL.CreateReimbursementRequestStatus(tblReimbursementStatus);
            EmployeeReimbursementResponseDto tblemployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblemployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblemployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblemployeeReimbursementResponseDto;
        }


        public List<ReimbursementRequestStatusDto> ReimbursementRequestStatusList()
        {
            List<ReimbursementRequestStatus> EmployeeReimbursementfromdb = _reimbursements_DL.ReimbursementRequestStatusList();
            List<ReimbursementRequestStatusDto> reimbursementRequestDtos = _mapper.Map<List<ReimbursementRequestStatusDto>>(EmployeeReimbursementfromdb);
            return reimbursementRequestDtos;
        }
        public async Task<List<ReimbursementRequestFieldDto>> GetReimbursementRequestsByManagerIdAsync(Guid managerId)
        {
            var reimbursementRequests = await _reimbursements_DL.GetReimbursementRequestsByManagerIdAsync(managerId);
            //var reimbursementRequestDtos = reimbursementRequests.Select(r => new ReimbursementRequestDto()).ToList();

            // Mapping ReimbursementRequest to ReimbursementRequestDto using AutoMapper
            List<ReimbursementRequestFieldDto> reimbursementRequestFieldDtos = _mapper.Map<List<ReimbursementRequestFieldDto>>(reimbursementRequests);
            return reimbursementRequestFieldDtos;
        }

        public async Task<List<ReimbursementRequestStatusFieldDto>> GetApprovedListbyManagerId(Guid managerId)
        {
            var reimbursementRequests = await _reimbursements_DL.GetApprovedListbyManagerId(managerId);

            List<ReimbursementRequestStatusFieldDto> reimbursementRequestStatusFieldDtos = _mapper.Map<List<ReimbursementRequestStatusFieldDto>>(reimbursementRequests);
            return reimbursementRequestStatusFieldDtos;
        }



        public async Task<ReimbursementRequestStatusDto> ReimbursementRequestStatusById(Guid ReimbursementsRequestStatusId)
        {
            var employeeReimbursement = await _reimbursements_DL.ReimbursementRequestStatusById(ReimbursementsRequestStatusId);
            ReimbursementRequestStatusDto reimbursementRequestDto = _mapper.Map<ReimbursementRequestStatusDto>(employeeReimbursement);
            return reimbursementRequestDto;
        }

        public async Task<EmployeeReimbursementResponseDto> ReimbursementRequesStatustUpdate(ReimbursementRequestStatusDto UserForReimbursement)
        {
            ReimbursementRequestStatus reimbursementRequestStatus = _mapper.Map<ReimbursementRequestStatus>(UserForReimbursement);

            var result = await _reimbursements_DL.ReimbursementRequesStatustUpdate(reimbursementRequestStatus);
            EmployeeReimbursementResponseDto tblEmployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblEmployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblEmployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblEmployeeReimbursementResponseDto;
        }

        public async Task<bool> DeleteReimbursementRequestStatus(Guid ReimbursementsRequestStatusId)
        {
            var ReimbursementToDelete = await _reimbursements_DL.DeleteReimbursementRequestStatus(ReimbursementsRequestStatusId);
            return ReimbursementToDelete != null;
        }




    }
}
