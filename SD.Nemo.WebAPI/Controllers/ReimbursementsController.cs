using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using Serilog;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReimbursementsController: ControllerBase
    {
        private static IReimbursements_BL _reimbursements_BL;
        public ReimbursementsController(IReimbursements_BL reimbursements_BL)
        {
            _reimbursements_BL = reimbursements_BL;
        }

        // Reimbursements Head

        [HttpPost("CreateReimbursementsHead")]
        public async Task<IActionResult> CreateReimbursementsHead([FromBody] ReimbursementsHeadRequestDto reimbursementsHeadRequestDto)
        {
            if (reimbursementsHeadRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _reimbursements_BL.CreateReimbursementsHead(reimbursementsHeadRequestDto);

            if (!result.IsSuccessfulReimbursementsHead)
            {
                return BadRequest(new ReimbursementsHeadResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("ReimbursementsHeadList")]
        public List<ReimbursementsHeadRequestDto> ReimbursementsHeadList()
        {
            return _reimbursements_BL.ReimbursementsHeadList();
        }


        [HttpGet("ReimbursementsHeadById")]
        public async Task<ActionResult<ReimbursementsHeadRequestDto>> ReimbursementsHeadById(Guid GuidReimbursementsHeadId)
        {
            var ReimbursementsHeadRequestDto = await _reimbursements_BL.ReimbursementsHeadById(GuidReimbursementsHeadId);
            if (ReimbursementsHeadRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (ReimbursementsHeadRequestDto);
        }

        [HttpPut("ReimbursementsHeadUpdate")]
        public async Task<ActionResult> ReimbursementsHeadUpdate([FromBody] ReimbursementsHeadRequestDto reimbursementsHeadRequestDto)
        {
            await _reimbursements_BL.ReimbursementsHeadUpdate(reimbursementsHeadRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteReimbursementsHead")]
        public async Task<bool> DeleteReimbursementsHead(Guid GuidReimbursementsHeadId)
        {
            var ReimbursementsHeadToDelete = await _reimbursements_BL.DeleteReimbursementsHead(GuidReimbursementsHeadId);

            return ReimbursementsHeadToDelete;
        }

        // Employee Reimbursement

        [HttpPost("CreateEmployeeReimbursement")]
        public async Task<IActionResult> CreateEmployeeReimbursement([FromBody] EmployeeReimbursementRequestDto employeeReimbursementsRequestDto)
        {
            if (employeeReimbursementsRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _reimbursements_BL.CreateEmployeeReimbursement(employeeReimbursementsRequestDto);

            if (!result.IsSuccessfulTblEmployeeReimbursement)
            {
                return BadRequest(new EmployeeReimbursementResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeReimbursementList")]
        public List<EmployeeReimbursementRequestDto> EmployeeReimbursementList()
        {
            return _reimbursements_BL.EmployeeReimbursementList();
        }


        [HttpGet("EmployeeReimbursementById")]
        public async Task<ActionResult<EmployeeReimbursementRequestDto>> EmployeeReimbursementById(Guid GuidEmployeeReimbursementsId)
        {
            var TblEmployeeReimbursementRequestDto = await _reimbursements_BL.EmployeeReimbursementById(GuidEmployeeReimbursementsId);
            if (TblEmployeeReimbursementRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (TblEmployeeReimbursementRequestDto);
        }

        [HttpPut("EmployeeReimbursementUpdate")]
        public async Task<ActionResult> EmployeeReimbursementUpdate([FromBody] EmployeeReimbursementRequestDto employeeReimbursementRequestDto)
        {
            await _reimbursements_BL.EmployeeReimbursementUpdate(employeeReimbursementRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeReimbursement")]
        public async Task<bool> DeleteEmployeeReimbursement(Guid GuidEmployeeReimbursementsId)
        {
            var employeeReimbursementToDelete = await _reimbursements_BL.DeleteEmployeeReimbursement(GuidEmployeeReimbursementsId);

            return employeeReimbursementToDelete;
        }


        //Reimburshment Master APis Created by priyanshu  ....................................................x...................................................x............................x




        [HttpPost("CreateReimbursementMaster")]
        public async Task<IActionResult> CreateReimbursementMaster([FromBody] ReimburshmentMasterDto reimburshmentMasterDto)
        {
            if (reimburshmentMasterDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _reimbursements_BL.CreateReimbursementMaster(reimburshmentMasterDto);

            if (!result.IsSuccessfulTblEmployeeReimbursement)
            {
                return BadRequest(new EmployeeReimbursementResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("ReimbursementMasterList")]
        public List<ReimburshmentMasterDto> ReimbursementMasterList()
        {
            return _reimbursements_BL.ReimbursementMasterList();
        }


        [HttpGet("ReimbursementMasterById")]
        public async Task<ActionResult<ReimburshmentMasterDto>> ReimbursementMasterById(Guid GuidReimbursementsId)
        {
            var ReimbursementRequestDto = await _reimbursements_BL.ReimbursementMasterById(GuidReimbursementsId);
            if (ReimbursementRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (ReimbursementRequestDto);
        }

        [HttpPut("ReimbursementMasterUpdate")]
        public async Task<ActionResult> ReimbursementMasterUpdate([FromBody] ReimburshmentMasterDto reimburshmentMasterDto)
        {
            await _reimbursements_BL.ReimbursementMasterUpdate(reimburshmentMasterDto);
            return NoContent();
        }


        [HttpDelete("DeleteReimbursementMaster")]
        public async Task<bool> DeleteReimbursementMaster(Guid GuidReimbursementsId)
        {
            var ReimbursementToDelete = await _reimbursements_BL.DeleteReimbursementMaster(GuidReimbursementsId);

            return ReimbursementToDelete;
        }



        //ReimburshmentLimit........................................x........................................x..............................................x...............................x

        //[AllowAnonymous]
        //[HttpPost("CreateReimbursementLimit")]
        //public async Task<IActionResult> CreateReimbursementLimit([FromBody] ReimburshmentLimitsDto reimburshmentLimitsDto)
        //{
        //    if (reimburshmentLimitsDto == null || !ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var result = await _reimbursements_BL.CreateReimbursementLimit(reimburshmentLimitsDto);

        //    if (!result.IsSuccessfulTblEmployeeReimbursement)
        //    {
        //        return BadRequest(new EmployeeReimbursementResponseDto { Errors = result.Errors });
        //    }

        //    return StatusCode(200);
        //}



        [AllowAnonymous]
        [HttpPost("CreateReimbursementLimit")]
        public async Task<IActionResult> CreateReimbursementLimit([FromBody] ReimburshmentLimitsDto reimburshmentLimitsDto)
        {
            if (reimburshmentLimitsDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _reimbursements_BL.CreateReimbursementLimit(reimburshmentLimitsDto);

            if (!result.IsSuccessfulTblEmployeeReimbursement)
            {
                return BadRequest(new EmployeeReimbursementResponseDto { Errors = result.Errors });
            }

            return Ok(result);
        }





        [HttpGet("ReimbursementLimitList")]
        public List<ReimburshmentLimitsFieldDto> ReimbursementLimitList()
        {
            return _reimbursements_BL.ReimbursementLimitList();
        }


        [HttpGet("ReimbursementLimitById")]
        public async Task<ActionResult<ReimburshmentLimitsFieldDto>> ReimbursementLimitById(Guid GuidReimbursementsLimitId)
        {
            var ReimbursementRequestDto = await _reimbursements_BL.ReimbursementLimitById(GuidReimbursementsLimitId);
            if (ReimbursementRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (ReimbursementRequestDto);
        }

        [HttpPut("ReimbursementLimitUpdate")]
        public async Task<ActionResult> ReimbursementLimitUpdate([FromBody] ReimburshmentLimitsDto reimburshmentLimitsDto)
        {
            await _reimbursements_BL.ReimbursementLimitUpdate(reimburshmentLimitsDto);
            return NoContent();
        }


        [HttpDelete("DeleteReimbursementLimit")]
        public async Task<bool> DeleteReimbursementLimit(Guid GuidReimbursementsLimitId)
        {
            var ReimbursementToDelete = await _reimbursements_BL.DeleteReimbursementLimit(GuidReimbursementsLimitId);

            return ReimbursementToDelete;
        }

        //ReimburshmentRequest........................................x........................................x..............................................x...............................x

        [HttpPost("CreateReimbursementRequest")]
        public async Task<IActionResult> CreateReimbursementRequest([FromBody] ReimbursementRequestDto reimburshmentLimitsDto)
        {
            Log.Information("Entering  CreateReimbursementRequest with Request:{ReimbursementRequestDto}", reimburshmentLimitsDto);
            if (reimburshmentLimitsDto == null || !ModelState.IsValid)
            {
                Log.Error("Invalid input provided for CreateReimbursementRequest. Request: {@ReimbursementRequestDto}, ModelState: {@ModelState}", reimburshmentLimitsDto, ModelState);
                return BadRequest(ModelState);
               
            }
            Log.Information("Entering _reimbursements_BL.CreateReimbursementRequest:{reimburshmentLimitsDto}", reimburshmentLimitsDto);
            var result = await _reimbursements_BL.CreateReimbursementRequest(reimburshmentLimitsDto);

            if (!result.IsSuccessfulTblEmployeeReimbursement)
            {
                Log.Error("Failed to create reimbursement request. Errors: {@Errors}", result.Errors);
                return BadRequest(new EmployeeReimbursementResponseDto { Errors = result.Errors });
            }
            Log.Information("Successfully CreateReimbursementRequest in Business Layer for: {@ReimbursementRequestDto}", reimburshmentLimitsDto);
            Log.Information("Exiting CreateReimbursementRequest in Controller with created details: {@ReimbursementRequestDto}", reimburshmentLimitsDto);
            return StatusCode(200);
        }






        [HttpGet("GetReimbursementRequest")]
        public List<ReimbursementRequestFieldDto> GetReimbursementRequest()
        {
            return _reimbursements_BL.GetReimbursementRequest();
        }

        [HttpGet("ReimbursementRequestList")]
        public List<ReimbursementRequestFieldDto> ReimbursementRequestList(Guid EmployeeID)
        {
            return _reimbursements_BL.ReimbursementRequestList(EmployeeID);
        }


        [HttpGet("ReimbursementRequestById")]
        public async Task<ActionResult<ReimbursementRequestFieldDto>> ReimbursementRequestById(Guid GuidReimbursementsRequestId)
        {
            var ReimbursementRequestDto = await _reimbursements_BL.ReimbursementRequestById(GuidReimbursementsRequestId);
            if (ReimbursementRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (ReimbursementRequestDto);
        }

        [HttpPut("ReimbursementRequestUpdate")]
        public async Task<ActionResult> ReimbursementRequestUpdate([FromBody] ReimbursementRequestDto reimbursementRequestDto)
        {
            await _reimbursements_BL.ReimbursementRequestUpdate(reimbursementRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteReimbursementRequest")]
        public async Task<bool> DeleteReimbursementRequest(Guid GuidReimbursementsRequestId)
        {
            var ReimbursementToDelete = await _reimbursements_BL.DeleteReimbursementRequest(GuidReimbursementsRequestId);

            return ReimbursementToDelete;
        }

        //ReimburshmentRequest Status........................................x........................................x..............................................x...............................x

        [HttpPost("CreateReimbursementRequestStatus")]
        public async Task<IActionResult> CreateReimbursementRequestStatus([FromBody] ReimbursementRequestStatusDto reimbursementRequestStatusDto)
        {
            if (reimbursementRequestStatusDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _reimbursements_BL.CreateReimbursementRequestStatus(reimbursementRequestStatusDto);

            if (!result.IsSuccessfulTblEmployeeReimbursement)
            {
                return BadRequest(new EmployeeReimbursementResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("ReimbursementRequestStatusList")]
        public List<ReimbursementRequestStatusDto> ReimbursementRequestStatusList()
        {
            return _reimbursements_BL.ReimbursementRequestStatusList();
        }
        //please use this Api for get a data on Managar Screen By Manager ID(EmployeeID)

        [HttpGet("GetByManagerId")]
        public async Task<IActionResult> GetByManagerId(Guid managerId)
        {
            if (managerId == Guid.Empty)
                return BadRequest("Invalid ManagerId");

            var reimbursementRequests = await _reimbursements_BL.GetReimbursementRequestsByManagerIdAsync(managerId);

            if (reimbursementRequests == null || !reimbursementRequests.Any())
                return NotFound("No Reimbursement Requests found for this Manager.");

            return Ok(reimbursementRequests);
        }

        [HttpGet("GetApprovedListbyManagerId")]
        public async Task<IActionResult> GetApprovedListbyManagerId(Guid managerId)
        {
            if (managerId == Guid.Empty)
                return BadRequest("Invalid ManagerId");

            var reimbursementRequests = await _reimbursements_BL.GetApprovedListbyManagerId(managerId);

            if (reimbursementRequests == null || !reimbursementRequests.Any())
                return NotFound("No Reimbursement Requests found for this Manager.");

            return Ok(reimbursementRequests);
        }



        [HttpGet("ReimbursementRequestStatusById")]
        public async Task<ActionResult<ReimbursementRequestStatusDto>> ReimbursementRequestStatusById(Guid ReimbursementsRequestStatusId)
        {
            var ReimbursementRequestStatusDto = await _reimbursements_BL.ReimbursementRequestStatusById(ReimbursementsRequestStatusId);
            if (ReimbursementRequestStatusDto == null)
            {
                return NotFound("invalid Id");
            }
            return (ReimbursementRequestStatusDto);
        }

        [HttpPut("ReimbursementRequesStatustUpdate")]
        public async Task<ActionResult> ReimbursementRequesStatustUpdate([FromBody] ReimbursementRequestStatusDto reimbursementRequestStatusDto)
        {
            await _reimbursements_BL.ReimbursementRequesStatustUpdate(reimbursementRequestStatusDto);
            return NoContent();
        }


        [HttpDelete("DeleteReimbursementRequestStatus")]
        public async Task<bool> DeleteReimbursementRequestStatus(Guid ReimbursementsRequestStatusId)
        {
            var ReimbursementToDelete = await _reimbursements_BL.DeleteReimbursementRequestStatus(ReimbursementsRequestStatusId);

            return ReimbursementToDelete;
        }



    }
}
