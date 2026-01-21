using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService_BL _employeeService_BL;
        private readonly IFaceService_BL _faceService_BL;
        public EmployeeController(IEmployeeService_BL employeeService_BL, IFaceService_BL faceService_BL)
        {
            _employeeService_BL = employeeService_BL;
            _faceService_BL = faceService_BL;
        }



        [HttpPost("CreateEmployeeBasicDetail")]
        public async Task<IActionResult> CreateEmployeeBasicDetail([FromBody] EmployeeBasicDetailRequestDto obj_EmployeeBasicDetailRequestDto)
        {
            if (obj_EmployeeBasicDetailRequestDto == null || !ModelState.IsValid)
                return BadRequest();

            var result = await _employeeService_BL.CreateEmployeeBasicDetail(obj_EmployeeBasicDetailRequestDto);


            if (!result.IsSuccessfulEmployeeBasicDetail)
            {

                return BadRequest(new EmployeeBasicDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        [HttpGet("EmployeeBasicDetailList")]
        public async Task<List<EmployeeBasicDetailRequestDto>> EmployeeBasicDetailList(Guid? companyBranchId = null)
        {
            return await _employeeService_BL.EmployeeBasicDetailList(companyBranchId);
        }

        [HttpGet("Emails")]
        public async Task<ActionResult<List<string>>> GetEmployeeEmails()
        {
            var emails = await _employeeService_BL.GetAllEmployeeEmailsAsync();
            return Ok(emails);
        }
        [AllowAnonymous]
        [HttpGet("GetAllRegisteredEmails")]
        public async Task<IActionResult> GetAllRegisteredEmails()
        {
            try
            {
                var emails = await _employeeService_BL.GetAllEmployeeEmailsAsync();
                
                // Add response headers to help verify all records are returned
                // These headers will show the total count and can help debug if UI is limiting results
                if (Response.Headers.ContainsKey("X-Total-Count"))
                {
                    Response.Headers.Remove("X-Total-Count");
                }
                Response.Headers.Append("X-Total-Count", emails.Count.ToString());
                
                return Ok(emails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving registered emails", message = ex.Message });
            }
        }

        [HttpGet("NamesWithCodes")]
        public async Task<ActionResult<List<EmployeeNameCodeDto>>> GetEmployeeNamesWithCodes()
        {
            var employees = await _employeeService_BL.GetEmployeeNamesWithCodesAsync();
            return Ok(employees);
        }



        [HttpGet("EmployeeBasicDetailById")]
        public async Task<ActionResult<EmployeeBasicDetailFieldResponseDto>> EmployeeBasicDetailById(Guid GuidEmployeeId)
        {
            var employeeBasicDetailRequestDto = await _employeeService_BL.EmployeeBasicDetailById(GuidEmployeeId);
            if (employeeBasicDetailRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeBasicDetailRequestDto);
        }

        [HttpPut("EmployeeBasicDetailUpdate")]
        public async Task<ActionResult> EmployeeBasicDetailUpdate([FromBody] commondto employeeBasicDetailRequestDto)
        {
            if (employeeBasicDetailRequestDto.EmployeeId == null || employeeBasicDetailRequestDto.CompanyId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeBasicDetailUpdate(employeeBasicDetailRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeBasicDetail")]
        public async Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId)
        {
            var employeeBasicDetailToDelet = await _employeeService_BL.DeleteEmployeeBasicDetail(GuidEmployeeId);

            return employeeBasicDetailToDelet;

        }


        //// Employe Contact Detail.................x......x...........x..............x......x.........x..





        [HttpPost("CreateEmployeeContactDetail")]
        public async Task<IActionResult> CreateEmployeeContactDetail([FromBody] EmployeeContactDetailDto obj_EmployeeContactDetailDto)
        {
            if (obj_EmployeeContactDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeContactDetail(obj_EmployeeContactDetailDto);


            if (!result.IsSuccessfulEmployeeContactDetail)
            {

                return BadRequest(new EmployeeContactDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeContactDetailList")]
        public List<EmployeeContactDetailDto> EmployeeContactDetailList()
        {
            return _employeeService_BL.EmployeeContactDetailList();
        }


        [HttpGet("EmployeeContactDetailListByEmployeeId")]
        public List<EmployeeContactDetailDto> EmployeeContactDetailListByEmployeeId(Guid EmployeeId)
        {
            return _employeeService_BL.EmployeeContactDetailListByEmployeeId(EmployeeId);
        }


        [HttpGet("EmployeeContactDetailById")]

        public async Task<ActionResult<EmployeeContactDetailDto>> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId)
        {
            var employeeContactDetailDto = await _employeeService_BL.EmployeeContactDetailById(GuidEmployeeContactDetailsId);
            if (employeeContactDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeContactDetailDto);
        }


        [HttpPut("EmployeeContactDetailUpdate")]
        public async Task<ActionResult> EmployeeContactDetailUpdate([FromBody] EmployeeContactDetailDto employeeContactDetailDto)
        {
            if (employeeContactDetailDto.EmployeeContactDetailsId == null || !ModelState.IsValid || employeeContactDetailDto.EmployeeId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeContactDetailUpdate(employeeContactDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeContactDetail")]
        public async Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId)
        {
            var employeeContactDetailToDelet = await _employeeService_BL.DeleteEmployeeContactDetail(GuidEmployeeContactDetailsId);

            return employeeContactDetailToDelet;

        }



        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..





        [HttpPost("CreateEmployeeFamilyContactDetail")]
        public async Task<IActionResult> CreateEmployeeFamilyContactDetail([FromBody] EmployeeContactDetailsFamilyDto obj_EmployeeContactDetailsFamilyDto)
        {
            if (obj_EmployeeContactDetailsFamilyDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeFamilyContactDetail(obj_EmployeeContactDetailsFamilyDto);


            if (!result.IsSuccessfulEmployeeFamilyContactDetail)
            {

                return BadRequest(new EmployeeContactDetailsFamilyResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeFamilyContactDetailList")]
        public List<EmployeeContactDetailsFamilyDto> EmployeeFamilyContactDetailList()
        {
            return _employeeService_BL.EmployeeFamilyContactDetailList();
        }


        [HttpGet("EmployeeFamilyConatctDetailListbyEmployeeFamilyId")]
        public List<EmployeeContactDetailsFamilyDto> EmployeeFamilyConatctDetailListbyEmployeeFamilyId(Guid EmployeeFamilyId)
        {
            return _employeeService_BL.EmployeeFamilyConatctDetailListbyEmployeeFamilyId(EmployeeFamilyId);
        }

        [HttpGet("GetFamilyDetailsbyemployeeId")]
        public async Task<IActionResult> GetFamilyDetails(Guid employeeId)
        {
            var result = await _employeeService_BL.GetFamilyDetailsAsync(employeeId);

            if (!result.Any())
                return NotFound("No family details found for the given EmployeeId.");

            return Ok(result);
        }

        [HttpGet("EmployeeFamilyContactDetailById")]

        public async Task<ActionResult<EmployeeContactDetailsFamilyDto>> EmployeeFamilyContactDetailById(Guid GuidEmployeeContactDetailsFamilyId)
        {
            var employeeContactDetailsFamilyDto = await _employeeService_BL.EmployeeFamilyContactDetailById(GuidEmployeeContactDetailsFamilyId);
            if (employeeContactDetailsFamilyDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeContactDetailsFamilyDto);
        }


        [HttpPut("EmployeeFamilyContactDetailUpdate")]
        public async Task<ActionResult> EmployeeFamilyContactDetailUpdate([FromBody] EmployeeContactDetailsFamilyDto employeeContactDetailsFamilyDto)
        {
            if (employeeContactDetailsFamilyDto.Id == null || !ModelState.IsValid || employeeContactDetailsFamilyDto.EmployeeFamilyId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeFamilyContactDetailUpdate(employeeContactDetailsFamilyDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeFamilyContactDetail")]
        public async Task<bool> DeleteEmployeeFamilyContactDetail(Guid GuidEmployeeContactDetailsFamilyId)
        {
            var employeeFamilyDetailToDelet = await _employeeService_BL.DeleteEmployeeFamilyContactDetail(GuidEmployeeContactDetailsFamilyId);

            return employeeFamilyDetailToDelet;

        }



        //// Employe Bank Detail.................x......x...........x..............x......x.........x..



        [HttpPost("CreateEmployeeBankDetail")]
        public async Task<IActionResult> CreateEmployeeBankDetail([FromBody] EmployeeBankDetailDto obj_EmployeeBankDetailDto)
        {
            if (obj_EmployeeBankDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeBankDetail(obj_EmployeeBankDetailDto);


            if (!result.IsSuccessfulEmployeeBankDetail)
            {

                return BadRequest(new EmployeeBankDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeBankDetailList")]
        public List<EmployeeBankDetailDto> EmployeeBankDetailList()
        {
            return _employeeService_BL.EmployeeBankDetailList();
        }

        [HttpGet("EmployeeBankDetailListByEmployeeId")]
        public List<EmployeeBankDetailFieldDto> EmployeeBankDetailListByEmployeeId(Guid EmployeeId)
        {
            return _employeeService_BL.EmployeeBankDetailListByEmployeeId(EmployeeId);
        }





        [HttpGet("EmployeeBankDetailById")]

        public async Task<ActionResult<EmployeeBankDetailDto>> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId)
        {
            var employeeBankDetailDto = await _employeeService_BL.EmployeeBankDetailById(GuidEmployeeBankDetailsId);
            if (employeeBankDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeBankDetailDto);
        }


        [HttpPut("EmployeeBankDetailUpdate")]
        public async Task<ActionResult> EmployeeBankDetailUpdate([FromBody] EmployeeBankDetailDto employeeBankDetailDto)
        {
            if (employeeBankDetailDto.Id == null || !ModelState.IsValid || employeeBankDetailDto.EmployeeId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeBankDetailUpdate(employeeBankDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeBankDetail")]
        public async Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId)
        {
            var employeeBankDetailToDelet = await _employeeService_BL.DeleteEmployeeBankDetail(GuidEmployeeBankDetailsId);

            return employeeBankDetailToDelet;

        }

        //// Employe Family  Detail.................x......x...........x..............x......x.........x..

        [HttpPost("CreateEmployeeFamilyDetail")]
        public async Task<IActionResult> CreateEmployeeFamilyDetail([FromBody] EmployeeFamilyDetailDto obj_EmployeeFamilyDetailDto)
        {
            if (obj_EmployeeFamilyDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeFamilyDetail(obj_EmployeeFamilyDetailDto);


            if (!result.IsSuccessfulEmployeeFamily)
            {

                return BadRequest(new EmployeeFamilyDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeFamilyDetailList")]
        public List<EmployeeFamilyDetailDto> EmployeeFamilyDetailList()
        {
            return _employeeService_BL.EmployeeFamilyDetailList();
        }


        [HttpGet("EmployeeFamilyDetailListbyEmployeeId")]
        public List<EmployeeFamilyDetailDto> EmployeeFamilyDetailListbyEmployeeId(Guid EmployeeId)
        {
            return _employeeService_BL.EmployeeFamilyDetailListbyEmployeeId(EmployeeId);
        }


        [HttpGet("EmployeeFamilyDetailById")]

        public async Task<ActionResult<EmployeeFamilyDetailDto>> EmployeeFamilyDetailById(Guid Id)
        {
            var employeeDto = await _employeeService_BL.EmployeeFamilyDetailById(Id);
            if (employeeDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeDto);
        }


        [HttpPut("EmployeeFamilyDetailUpdate")]
        public async Task<ActionResult> EmployeeFamilyDetailUpdate([FromBody] EmployeeFamilyDetailDto employeeFamilyDetailDto)
        {
            if (employeeFamilyDetailDto.EmployeeFamilyId == null || !ModelState.IsValid || employeeFamilyDetailDto.EmployeeId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeFamilyDetailUpdate(employeeFamilyDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeFamilyDetail")]
        public async Task<bool> DeleteEmployeeFamilyDetail(Guid Id)
        {
            var employeeFamilyDetailToDelet = await _employeeService_BL.DeleteEmployeeFamilyDetail(Id);

            return employeeFamilyDetailToDelet;

        }


        //// Employe Eduction  Detail.................x......x...........x..............x......x.........x..



        [HttpPost("CreateEmployeeEducationDetail")]
        public async Task<IActionResult> CreateEmployeeEducationDetail([FromBody] EmployeeEducationDetailDto obj_EmployeeEducationDetailDto)
        {
            if (obj_EmployeeEducationDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeEducationDetail(obj_EmployeeEducationDetailDto);


            if (!result.IsSuccessfulEmployeeEducationDetail)
            {

                return BadRequest(new EmployeeEducationDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeEducationDetailList")]
        public List<EmployeeEducationDetailDto> EmployeeEducationDetailList()
        {
            return _employeeService_BL.EmployeeEducationDetailList();
        }


        [HttpGet("EmployeeEductionDetailListbyEmployeeId")]
        public List<EmployeeEducationDetailDto> EmployeeEductionDetailListbyEmployeeId(Guid EmployeeId)
        {
            return _employeeService_BL.EmployeeEductionDetailListbyEmployeeId(EmployeeId);
        }


        [HttpGet("EmployeeEducationDetailById")]

        public async Task<ActionResult<EmployeeEducationDetailDto>> EmployeeEducationDetailById(Guid Id)
        {
            var employeeEducationDto = await _employeeService_BL.EmployeeEducationDetailById(Id);
            if (employeeEducationDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeEducationDto);
        }


        [HttpPut("EmployeeEducationDetailUpdate")]
        public async Task<ActionResult> EmployeeEducationDetailUpdate([FromBody] EmployeeEducationDetailDto employeeEducationDetailDto)
        {
            if (employeeEducationDetailDto.EmployeeEducationDetailsId == null || !ModelState.IsValid || employeeEducationDetailDto.EmployeeId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeEducationDetailUpdate(employeeEducationDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeEducationDetail")]
        public async Task<bool> DeleteEmployeeEducationDetail(Guid Id)
        {
            var employeeEducationDetailToDelet = await _employeeService_BL.DeleteEmployeeEducationDetail(Id);

            return employeeEducationDetailToDelet;

        }

      
       /// Employee Personal Detail ..............................X.....................X...........................X...
      


        [HttpPost("CreateEmployeePersonalDetail")]
        public async Task<IActionResult> CreateEmployeePersonalDetail([FromBody] EmployeePersonalDetailDto obj_EmployeePersonalDetailDto)
        {
            if (obj_EmployeePersonalDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeePersonalDetail(obj_EmployeePersonalDetailDto);


            if (!result.IsSuccessfulEmployeePersonalDetailDto)
            {

                return BadRequest(new EmployeePersonalDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeePersonalDetailList")]
        public List<EmployeePersonalDetailDto> EmployeePersonalDetailList()
        {
            return _employeeService_BL.EmployeePersonalDetailList();
        }


        [HttpGet("EmployeePersonalDetailFieldDtoListbyEmployeeId")]
        public List<EmployeePersonalDetailFieldDto> EmployeePersonalDetailFieldDtoListbyEmployeeId(Guid EmployeeId)
        {
            return _employeeService_BL.EmployeePersonalDetailFieldDtoListbyEmployeeId(EmployeeId);
        }


        [HttpGet("EmployeePersonalDetailById")]

        public async Task<ActionResult<EmployeePersonalDetailDto>> EmployeePersonalDetailById(Guid Id)
        {
            var employeePersonalDetailDto = await _employeeService_BL.EmployeePersonalDetailById(Id);
            if (employeePersonalDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeePersonalDetailDto);
        }


        [HttpPut("EmployeePersonalDetailUpdate")]
        public async Task<ActionResult> EmployeePersonalDetailUpdate([FromBody] EmployeePersonalDetailDto employeePersonalDetailDto)
        {
            if (employeePersonalDetailDto.EmployeePersonalDetailsId == null || !ModelState.IsValid || employeePersonalDetailDto.EmployeeId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeePersonalDetailUpdate(employeePersonalDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeePersonalDetail")]
        public async Task<bool> DeleteEmployeePersonalDetail(Guid Id)
        {
            var employeePersonalDetailToDelet = await _employeeService_BL.DeleteEmployeePersonalDetail(Id);

            return employeePersonalDetailToDelet;

        }





        /// Employee Identification Detail ..............................X.....................X...........................X...



        [HttpPost("CreateEmployeeIdentificationDetail")]
        public async Task<IActionResult> CreateEmployeeIdentificationDetail([FromBody] EmployeeIdentificationProofDto employeeIdentificationProofDto)
        {
            if (employeeIdentificationProofDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeIdentificationDetail(employeeIdentificationProofDto);


            if (!result.IsSuccessfulEmployeeIdentificationProof)
            {

                return BadRequest(new EmployeeIdentificationProofResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeIdentificationDetailList")]
        public List<EmployeeIdentificationProofDto> EmployeeIdentificationDetailList()
        {
            return _employeeService_BL.EmployeeIdentificationDetailList();
        }


        [HttpGet("EmployeeIdentificationDetailListbyEmployeeId")]
        public List<EmployeeIdentificationProofDto> EmployeeIdentificationDetailListbyEmployeeId(Guid EmployeeId)
        {
            return _employeeService_BL.EmployeeIdentificationDetailListbyEmployeeId(EmployeeId);
        }


        [HttpGet("EmployeeIdentificationDetailById")]

        public async Task<ActionResult<EmployeeIdentificationProofDto>> EmployeeIdentificationDetailById(Guid Id)
        {
            var employeeIdentificationDetailDto = await _employeeService_BL.EmployeeIdentificationDetailById(Id);
            if (employeeIdentificationDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeIdentificationDetailDto);
        }


        [HttpPut("EmployeeIdentificationDetailUpdate")]
        public async Task<ActionResult> EmployeeIdentificationDetailUpdate([FromBody] EmployeeIdentificationProofDto employeeIdentificationProofDto)
        {
            if (employeeIdentificationProofDto.EmployeeIdentificationProofId == null || !ModelState.IsValid || employeeIdentificationProofDto.EmployeeId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeIdentificationDetailUpdate(employeeIdentificationProofDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeIdentificationDetail")]
        public async Task<bool> DeleteEmployeeIdentificationDetail(Guid Id)
        {
            var employeeIdentificationDetailToDelet = await _employeeService_BL.DeleteEmployeeIdentificationDetail(Id);

            return employeeIdentificationDetailToDelet;

        }




        /// Employee StatutoryIdentityNo ..............................X.....................X...........................X...



        [HttpPost("CreateEmployeeStatutoryIdentityNo")]
        public async Task<IActionResult> CreateEmployeeStatutoryIdentityNo([FromBody] EmployeeStatutoryIdentityNoDto employeeStatutoryIdentityNoDto)
        {
            if (employeeStatutoryIdentityNoDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeStatutoryIdentityNo(employeeStatutoryIdentityNoDto);


            if (!result.IsSuccessfulEmployeeStatutoryIdentity)
            {

                return BadRequest(new EmployeeStatutoryIdentityNoResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeStatutoryIdentityList")]
        public List<EmployeeStatutoryIdentityNoDto> EmployeeStatutoryIdentityList()
        {
            return _employeeService_BL.EmployeeStatutoryIdentityList();
        }


        [HttpGet("EmployeeStatutoryIdentityListbyEmployeeId")]
        public List<EmployeeStatutoryIdentityNoDto> EmployeeStatutoryIdentityListbyEmployeeId(Guid EmployeeId)
        {
            return _employeeService_BL.EmployeeStatutoryIdentityListbyEmployeeId(EmployeeId);
        }


        [HttpGet("EmployeeStatutoryIdentityById")]

        public async Task<ActionResult<EmployeeStatutoryIdentityNoDto>> EmployeeStatutoryIdentityById(Guid Id)
        {
            var employeeStatutoryIdentityNoDto = await _employeeService_BL.EmployeeStatutoryIdentityById(Id);
            if (employeeStatutoryIdentityNoDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeStatutoryIdentityNoDto);
        }


        [HttpPut("EmployeeStatutoryIdentityUpdate")]
        public async Task<ActionResult> EmployeeStatutoryIdentityUpdate([FromBody] EmployeeStatutoryIdentityNoDto employeeStatutoryIdentityNoDto)
        {
            if (employeeStatutoryIdentityNoDto.Id == null || !ModelState.IsValid || employeeStatutoryIdentityNoDto.EmployeeId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeStatutoryIdentityUpdate(employeeStatutoryIdentityNoDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeStatutoryIdentity")]
        public async Task<bool> DeleteEmployeeStatutoryIdentity(Guid Id)
        {
            var employeeStatutoryIdentityToDelet = await _employeeService_BL.DeleteEmployeeStatutoryIdentity(Id);

            return employeeStatutoryIdentityToDelet;

        }



        //EmployeeFamilyIdentificationAPis.............................x.................................................x..................................x..............................x

        [HttpPost("CreateEmployeeFamilyIdentification")]
        public async Task<IActionResult> CreateEmployeeFamilyIdentification([FromBody] EmployeeFamilyIdentificationProofDto obj_EmployeeFamilyIdentificationProofDto)
        {
            if (obj_EmployeeFamilyIdentificationProofDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeFamilyIdentification(obj_EmployeeFamilyIdentificationProofDto);


            if (!result.IsSuccessfulEmployeeFamilyContactDetail)
            {

                return BadRequest(new EmployeeContactDetailsFamilyResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeFamilyIdenficationList")]
        public List<EmployeeFamilyIdentificationProofDto> EmployeeFamilyIdenficationList()
        {
            return _employeeService_BL.EmployeeFamilyIdenficationList();
        }


        [HttpGet("EmployeeFamilyIdentificationListbyEmployeeFamilyId")]
        public List<EmployeeFamilyIdentificationProofDto> EmployeeFamilyIdentificationListbyEmployeeFamilyId(Guid EmployeeFamilyId)
        {
            return _employeeService_BL.EmployeeFamilyIdentificationListbyEmployeeFamilyId(EmployeeFamilyId);
        }


        [HttpGet("EmployeeFamilyIdentificationById")]

        public async Task<ActionResult<EmployeeFamilyIdentificationProofDto>> EmployeeFamilyIdentificationById(Guid EmployeeFamilyIdentificationProofId)
        {
            var employeeIdentificationFamilyDto = await _employeeService_BL.EmployeeFamilyIdentificationById(EmployeeFamilyIdentificationProofId);
            if (employeeIdentificationFamilyDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeIdentificationFamilyDto);
        }


        [HttpPut("EmployeeFamilyIdentificationUpdate")]
        public async Task<ActionResult> EmployeeFamilyIdentificationUpdate([FromBody] EmployeeFamilyIdentificationProofDto employeeFamilyIdentificationProof)
        {
            if (employeeFamilyIdentificationProof.EmployeeFamilyIdentificationProofId == null || !ModelState.IsValid || employeeFamilyIdentificationProof.EmployeeFamilyId == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeFamilyIdentificationUpdate(employeeFamilyIdentificationProof);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeFamilyIdentification")]
        public async Task<bool> DeleteEmployeeFamilyIdentification(Guid EmployeeFamilyIdentificationProofId)
        {
            var employeeFamilyDetailToDelet = await _employeeService_BL.DeleteEmployeeFamilyIdentification(EmployeeFamilyIdentificationProofId);

            return employeeFamilyDetailToDelet;

        }


        //PfPreviousEmployeeDetail..................................x............................................x................................................x........................x

        [HttpPost("CreatePfPreviousEmployeeDetail")]
        public async Task<IActionResult> CreatePfPreviousEmployeeDetail([FromBody] PfPreviousEmployeeDetailDto obj_PfPreviousEmployeeDetailDto)
        {
            if (obj_PfPreviousEmployeeDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreatePfPreviousEmployeeDetail(obj_PfPreviousEmployeeDetailDto);


            if (!result.IsSuccessfulItPreviousEmployment)
            {

                return BadRequest(new ItPreviousEmploymentResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PfPreviousEmployeeDetailList")]
        public List<PfPreviousEmployeeDetailDto> PfPreviousEmployeeDetailList()
        {
            return _employeeService_BL.PfPreviousEmployeeDetailList();
        }


        [HttpGet("PfPreviousEmployeeDetailListByEmployeeId")]
        public List<PfPreviousEmployeeDetailDto> PfPreviousEmployeeDetailListByEmployeeId(Guid EmployeeId)
        {
            return _employeeService_BL.PfPreviousEmployeeDetailListByEmployeeId(EmployeeId);
        }


        [HttpGet("PfPreviousEmployeeDetailById")]

        public async Task<ActionResult<PfPreviousEmployeeDetailDto>> PfPreviousEmployeeDetailById(Guid PfPreviousEmployeeDetailId)
        {
            var PFPreviousEmploymentFieldResponse = await _employeeService_BL.PfPreviousEmployeeDetailById(PfPreviousEmployeeDetailId);
            if (PFPreviousEmploymentFieldResponse == null)
            {
                return NotFound("invalid Id");
            }
            return (PFPreviousEmploymentFieldResponse);
        }


        [HttpPut("PfPreviousEmployeeDetailUpdate")]
        public async Task<ActionResult> PfPreviousEmployeeDetailUpdate([FromBody] PfPreviousEmployeeDetailDto pfPreviousEmployeeDetail)
        {
            if (pfPreviousEmployeeDetail.PfPreviousEmployeeDetailId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _employeeService_BL.PfPreviousEmployeeDetailUpdate(pfPreviousEmployeeDetail);
            return NoContent();
        }


        [HttpPost("SaveFace")]
        public async Task<IActionResult> SaveFace([FromBody] SaveFaceRequestDto request)
        {
            if (request == null || !ModelState.IsValid)
                return BadRequest();

            await _faceService_BL.SaveFaceAsync(request);
            return Ok();
        }

        [HttpGet("KioskData")]
        public async Task<ActionResult<List<KioskDataResponseDto>>> GetKioskData()
        {
            var result = await _faceService_BL.GetKioskDataAsync();
            return Ok(result);
        }

        [HttpDelete("DeletePfPreviousEmployeeDetail")]
        public async Task<bool> DeletePfPreviousEmployeeDetail(Guid PfPreviousEmployeeDetailId)
        {
            var pfPreviousEmployeeDetailId = await _employeeService_BL.DeletePfPreviousEmployeeDetail(PfPreviousEmployeeDetailId);

            return pfPreviousEmployeeDetailId;

        }

        [HttpGet("GetEmployeeDocuments")]
        public IActionResult GetEmployeeDocuments(Guid employeeId)
        {
           
                var documents = _employeeService_BL.GetEmployeeDocuments(employeeId);

                if (documents == null || documents.Count == 0)
                {
                    return NotFound("No documents found for the given EmployeeId.");
                }

                return Ok(documents);
            }


        [HttpGet("GetNomineesWithContacts")]
        public async Task<IActionResult> GetNomineesWithContacts(Guid employeeid)
        {
            var data = await _employeeService_BL.GetNomineesWithContactsAsync(employeeid);
            return Ok(data);
        }

        [HttpPost("ArchiveEmployeeContacts")]
        public async Task<IActionResult> ArchiveEmployeeContacts()
        {
            try
            {
                await _employeeService_BL.ArchiveOldContactsAsync();
                return Ok("Archival completed successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }




        [HttpPost("SetRetentionYears")]
        public async Task<IActionResult> SetRetentionYears(string tableName, int years)
        {
            await _employeeService_BL.SetRetentionYearsAsync(tableName, years);
            return Ok($"Retention period for {tableName} set to {years} years.");
        }


        [HttpGet("GetRetentionSetting")]
        public async Task<IActionResult> GetRetentionSetting(string tableName)
        {
            var setting = await _employeeService_BL.GetRetentionSettingAsync(tableName);

            if (setting == null)
                return NotFound($"No retention setting found for table '{tableName}'.");

            return Ok(new
            {
                TableName = setting.TableName,
                RetentionYears = setting.RetentionYears,
                UpdatedOn = setting.UpdatedOn
            });
        }

        [HttpGet("GetActiveIds")]
        public async Task<IActionResult> GetActiveIds(Guid employeeId)
        {
            var result = await _employeeService_BL.GetActiveEmployeeIdsAsync(employeeId);
            return Ok(result);
        }

        [HttpGet("GetAllActiveIds")]
        public async Task<IActionResult> GetAllActiveIds()
        {
            var result = await _employeeService_BL.GetAllActiveEmployeeIdsAsync();
            return Ok(result);
        }





    }
}


