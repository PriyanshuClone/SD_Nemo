using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeCommonController : ControllerBase
    {

        private readonly IEmployeeCommon_BL _EmployeeCommon_BL;
        public EmployeeCommonController(IEmployeeCommon_BL EmployeeCommon_BL)
        {
            _EmployeeCommon_BL = EmployeeCommon_BL;
        }

        [HttpPost("CreateEmployeeCommon")]
        public async Task<IActionResult> CreateEmployeeCommon([FromBody] EmployeeUploadDto obj_EmployeeCommonDto)
        {
            if (obj_EmployeeCommonDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeCommon_BL.CreateEmployeeCommon(obj_EmployeeCommonDto);

            if (!result.IsSuccessfulEmployeeCommon)
            {

                return BadRequest(new EmployeeCommonResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        [HttpGet("EmployeeBasicDetailAndPersonalList")]
        public async Task<ActionResult<List<EmployeePersonalDetailFieldDto>>> EmployeeBasicDetailAndPersonalList()
        {
            var result = await _EmployeeCommon_BL.EmployeeBasicDetailAndPersonalListAsync();
            return Ok(result);
        }



        [AllowAnonymous]
        [HttpPost("PostEmployeeBulkInsertion")]
        public async Task<IActionResult> PostEmployeeBulkInsertion([FromBody] List<EmployeeCommonDto> employeeList)
        {
            try
            {
                if (employeeList == null || !ModelState.IsValid)
                    return BadRequest(new { message = "Invalid request payload." });

                var resultList = await _EmployeeCommon_BL.PostEmployeeBulkInsertion(employeeList);

                return Ok(resultList);
            }
            catch (DbUpdateException ex)
            {
                // If our BL layer wrapped this with a detailed message, use that, otherwise use inner exception details
                var errorMessage = ex.Message;
                if (errorMessage.Contains("An error occurred while saving the entity changes") && ex.InnerException != null)
                {
                    errorMessage = ex.InnerException.Message;
                }
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Error = new
                    {
                        Message = "Database error occurred during bulk employee insertion.",
                        DetailedError = errorMessage,
                        Controller = "EmployeeCommon",
                        Action = "PostEmployeeBulkInsertion",
                        ErrorType = "DbUpdateException"
                    }
                });
            }
            catch (Exception ex)
            {
                // Extract full exception chain for detailed error reporting
                var errorMessages = new List<string>();
                Exception currentEx = ex;
                int depth = 0;
                while (currentEx != null && depth < 10)
                {
                    errorMessages.Add($"[{currentEx.GetType().Name}]: {currentEx.Message}");
                    currentEx = currentEx.InnerException;
                    depth++;
                }
                
                var fullErrorMessage = string.Join(" -> ", errorMessages);
                
                // If our BL layer provided a detailed message (contains "Error bulk inserting" or "Full error chain"), use it
                // Otherwise, use the full exception chain
                var detailedError = ex.Message;
                if (ex.Message.Contains("Error bulk inserting") || ex.Message.Contains("Full error chain"))
                {
                    detailedError = ex.Message; // Use our detailed wrapper message
                }
                else
                {
                    detailedError = fullErrorMessage; // Use full chain
                }
                
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Error = new
                    {
                        Message = "An unexpected error occurred. Please contact support.",
                        DetailedError = detailedError,
                        Controller = "EmployeeCommon",
                        Action = "PostEmployeeBulkInsertion",
                        ErrorType = "UnhandledException",
                        Source = ex.Source
                    }
                });
            }
        }



        [HttpGet("GetAllEmployeeBankAndStatutory")]
        public async Task<IActionResult> GetAllEmployeeBankAndStatutoryAsync()
        {
            var result = await _EmployeeCommon_BL.GetAllEmployeeBankAndStatutoryAsync();
            if (result == null || !result.Any())
                return NotFound("No employee data found.");

            return Ok(result);
        }



        [HttpGet("GetAllEmployeedata")]
        public async Task<IActionResult> GetAllEmployeedata([FromQuery] Guid? companyBranchId = null)
        {
            var result = await _EmployeeCommon_BL.GetAllEmployeeReportsAsync(companyBranchId);
            if (result == null || !result.Any())
                return NotFound("No employee data found.");

            return Ok(result);
        }




        [HttpGet("GetEmployeeColumns")]
        public async Task<IActionResult> GetEmployeeColumns()
        {
            var columnNames = await _EmployeeCommon_BL.GetEmployeeColumnNamesAsync();
            return Ok(columnNames);
        }



        [HttpPost("CreateEmployeeContactDetail")]
        public async Task<IActionResult> CreateEmployeeContactDetail([FromBody] EmployeeContactDetailDto obj_EmployeeContactDetailDto)
        {
            if (obj_EmployeeContactDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeCommon_BL.CreateEmployeeContactDetail(obj_EmployeeContactDetailDto);


            if (!result.IsSuccessfulEmployeeContactDetail)
            {

                return BadRequest(new EmployeeContactDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpPost("BulkInsertFamilyDetails")]
        public async Task<IActionResult> BulkInsertFamilyDetails([FromBody] List<EmployeeFamilyBulkDto> familyDtos)
        {
            if (familyDtos == null || !familyDtos.Any())
                return BadRequest("No family details provided.");

            var result = await _EmployeeCommon_BL.BulkInsertFamilyDetails(familyDtos);
            return Ok(result);
        }



        [HttpPost("BulkInsertPersonalDetails")]
        public async Task<IActionResult> BulkInsertPersonalDetails([FromBody] List<EmployeePersonalBulkDto> familyDtos)
        {
            if (familyDtos == null || !familyDtos.Any())
                return BadRequest("No family details provided.");

            var result = await _EmployeeCommon_BL.BulkInsertPersonalDetails(familyDtos);
            return Ok(result);
        }




        [HttpPost("BulkInsertContactDetails")]
        public async Task<IActionResult> BulkInsertContactDetails([FromBody] List<EmployeeContactBulkDto> contact)
        {
            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertContactDetails(contact);
                return Ok(result);
            }
            catch (DbUpdateException ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { message = errorMessage });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("BulkUpdateContactDetails")]
        public async Task<IActionResult> BulkUpdateContactDetails([FromBody] List<EmployeeContactBulkUpdateDto> contact)
        {
            try
            {
                if (contact == null || !contact.Any())
                    return BadRequest("No contact details provided.");

                var result = await _EmployeeCommon_BL.BulkUpdateContactDetails(contact);
                return Ok(result);
            }
            catch (DbUpdateException ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { message = errorMessage });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        



        [HttpPost("BulkInsertBasicDetails")]
        public async Task<IActionResult> BulkInsertBasicDetails([FromBody] List<EmployeeBasicBulkDto> basicList)
        {
            if (basicList == null || !ModelState.IsValid)
                return BadRequest("Invalid request payload.");

            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertBasicDetails(basicList);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPost("BulkInsertContactFamilyDetails")]
        public async Task<IActionResult> BulkInsertContactFamilyDetails([FromBody] List<EmployeeContactFamilyBulkDto> contactList)
        {
            if (contactList == null || !ModelState.IsValid)
                return BadRequest("Invalid request payload.");

            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertContactFamilyDetails(contactList);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPost("BulkInsertBankDetails")]
        public async Task<IActionResult> BulkInsertBankDetails([FromBody] List<EmployeeBankBulkDto> bankList)
        {
            if (bankList == null || !ModelState.IsValid)
                return BadRequest("Invalid request payload.");

            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertBankDetails(bankList);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPost("BulkInsertEducationDetails")]
        public async Task<IActionResult> BulkInsertEducationDetails([FromBody] List<EmployeeEducationBulkDto> educationList)
        {
            if (educationList == null || !ModelState.IsValid)
                return BadRequest("Invalid request payload.");

            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertEducationDetails(educationList);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("BulkInsertIdentificationProofs")]
        public async Task<IActionResult> BulkInsertIdentificationProofs([FromBody] List<EmployeeIdentificationBulkDto> identificationList)
        {
            if (identificationList == null || !ModelState.IsValid)
                return BadRequest("Invalid request payload.");

            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertIdentificationProofs(identificationList);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("BulkInsertStatutoryIdentities")]
        public async Task<IActionResult> BulkInsertStatutoryIdentities([FromBody] List<EmployeeStatutoryBulkDto> statutoryList)
        {
            if (statutoryList == null || !ModelState.IsValid)
                return BadRequest("Invalid request payload.");

            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertStatutoryIdentities(statutoryList);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("BulkInsertPfPreviousEmployeeDetails")]
        public async Task<IActionResult> BulkInsertPfPreviousEmployeeDetails([FromBody] List<PfPreviousEmployeeBulkDto> bulkDtos)
        {
            if (bulkDtos == null || !bulkDtos.Any())
                return BadRequest("No data provided");

            var result = await _EmployeeCommon_BL.BulkInsertPfPreviousEmployeeDetails(bulkDtos);
            return Ok(result);
        }


        [HttpPost("BulkInsertAddressDetails")]
        public async Task<IActionResult> BulkInsertAddressDetails([FromBody] List<AddressDetailBulkDto> addressBulkDtos)
        {
            try
            {
                if (addressBulkDtos == null || !addressBulkDtos.Any())
                    return BadRequest(new { message = "Address details are required." });

                var result = await _EmployeeCommon_BL.BulkInsertAddressDetails(addressBulkDtos);
                return Ok(result);
            }
            catch (DbUpdateException ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { message = errorMessage });
            }
            catch (Exception ex)
            {
                // Return the actual exception message instead of a generic one
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { message = errorMessage });
            }

        }





        [HttpPost("BulkInsertNominees")]
        public async Task<IActionResult> BulkInsertNominees([FromBody] List<EmployeeNomineeBulkDto> nomineeBulkDtos)
        {
            if (nomineeBulkDtos == null || !nomineeBulkDtos.Any())
                return BadRequest("Nominee details are required.");

            var result = await _EmployeeCommon_BL.BulkInsertNominees(nomineeBulkDtos);
            return Ok(result);
        }


        [HttpPost("BulkInsertItPreviousEmployments")]
        public async Task<IActionResult> BulkInsertItPreviousEmployments([FromBody] List<ItPreviousEmploymentBulkDto> previousEmployments)
        {
            var result = await _EmployeeCommon_BL.BulkInsertItPreviousEmployments(previousEmployments);
            return Ok(result);
        }


        [HttpPost("BulkInsertEmployeepfDetails")]
        public async Task<IActionResult> BulkInsertEmployeepfDetails([FromBody] EmployeePfbulkDetailDto employeePfBulkDetailDto)
        {
          
            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertEmployeePfDetails(employeePfBulkDetailDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("BulkInsertEmployeevpfDetails")]
        public async Task<IActionResult> BulkInsertEmployeevpfDetails([FromBody] EmployeebulkVpfDetailDto employeePfBulkDetailDto)
        {

            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertEmployeeVpfDetails(employeePfBulkDetailDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost("BulkInsertEmployeeEsiDetails")]
        public async Task<IActionResult> BulkInsertEmployeeEsiDetails([FromBody] Employeeesibulkdetails employeeEsiBulkDetailDto)
        {
            if (employeeEsiBulkDetailDto == null || employeeEsiBulkDetailDto.esiDetailRequestDtos == null || employeeEsiBulkDetailDto.esiDetailRequestDtos.Count == 0)
            {
                return BadRequest("No ESI details provided.");
            }

            try
            {
                var result = await _EmployeeCommon_BL.BulkInsertEmployeeEsiDetails(employeeEsiBulkDetailDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }





    }
}

