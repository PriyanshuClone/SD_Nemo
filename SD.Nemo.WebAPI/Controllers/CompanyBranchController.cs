using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using System.Web.Http.Results;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyBranchController : ControllerBase
    {
        private readonly ICompanyBranchService_BL  _CompanyBranchService_BL;
        private readonly ILogger<CompanyBranchController> _logger;

        public CompanyBranchController(ICompanyBranchService_BL CompanyBranchService_BL, ILogger<CompanyBranchController> logger)
        {
            _CompanyBranchService_BL = CompanyBranchService_BL;
            _logger = logger;
        }


        /// <summary>
        /// this is controller
        /// </summary>
        /// <param name="obj_CompanyBrachRequestDto"></param>
        /// <returns></returns>
        [HttpPost("CreateCompanyBranch")]
        public async Task<IActionResult> CreateCompanyBranch([FromBody] CompanyBrachRequestDto obj_CompanyBrachRequestDto)
        {
            _logger.LogInformation("CreateCompanyBranch in Controller start with Request: {obj_CompanyBrachRequestDto}", obj_CompanyBrachRequestDto);

            if (obj_CompanyBrachRequestDto == null ||   !ModelState.IsValid)
                return BadRequest();

            _logger.LogInformation(" _CompanyBranchService_BL.CreateCompanyBranch start here..");
            var result = await _CompanyBranchService_BL.CreateCompanyBranch(obj_CompanyBrachRequestDto);


            if (!result.IsSuccessfulCompanyBranchCreate)
            {
                _logger.LogError("CreateCompanyBranch failed with errors: {Errors}", result.Errors);
                return BadRequest(new CompanyBranchResponseDto { Errors = result.Errors });
            }

            _logger.LogInformation("CreateCompanyBranch completed successfully with Response: {result}", result);
            return Ok(result);
            //return StatusCode(200);

        }



        [HttpGet("CompanyBranchList")]
        public List<CompanyBrachRequestDto> CompanyBranchList()
        {
            _logger.LogInformation("CompanyBranchList in  controller start here..");

            _logger.LogInformation("_CompanyBranchService_BL.CompanyBranchList start here ..");
            var result = _CompanyBranchService_BL.CompanyBranchList();
            _logger.LogInformation("CompanyBranchList completed successfully with Response: { result}", result);
            return result;
        }


        [HttpGet("CompanyBranchListByCompanyGuid")]
        public List<CompanyBrachFildResponseDto> CompanyBranchListByCompanyGuid(Guid CompanyId)
        {
            _logger.LogInformation("CompanyBranchListByCompanyGuid in  controller start here ..{CompanyId}", CompanyId);

            _logger.LogInformation("CompanyBranchListByCompanyGuid in BAL start here..");
            var result= _CompanyBranchService_BL.CompanyBranchListByCompanyGuid(CompanyId);

            _logger.LogInformation("CompanyBranchListByCompanyGuid in  controller with response here ..{result}", result);

            return result;
        }





        [HttpGet("CompanyBranchById")]
        public async Task<ActionResult<CompanyBrachRequestDto>> CompanyBranchById(Guid GuidCompanyBranchId)
        {
            _logger.LogInformation("CompanyBranchById in controller with {GuidCompanyBranchId}" , GuidCompanyBranchId);

            _logger.LogInformation(" _CompanyBranchService_BL.CompanyBranchById start here ..");
            var companyBrachRequestDto = await _CompanyBranchService_BL.CompanyBranchById(GuidCompanyBranchId);
            if (companyBrachRequestDto == null)
            {
                _logger.LogError("failed to fetch id");
                return NotFound("invalid Id");
            }

            _logger.LogInformation("CompanyBranchById in controller with  Response {companyBrachRequestDto}", companyBrachRequestDto);
            return (companyBrachRequestDto);
        }



        [HttpPut("CompanyBranchUpdate")]
        public async Task<ActionResult> CompanyBranchUpdate([FromBody] CompanyBrachRequestDto companyBrachRequestDto)
        {
            _logger.LogInformation("CompanyBranchUpdate in controller with Request{companyBrachRequestDto}", companyBrachRequestDto);
            if (companyBrachRequestDto.Id == null || companyBrachRequestDto.CompanyId == null || !ModelState.IsValid)
            {
                _logger.LogError("Invalid request data for CompanyBranchUpdate.");
                return BadRequest();
            }
            _logger.LogInformation("CompanyBranchUpdate in BAl end here..");
             await _CompanyBranchService_BL.CompanyBranchUpdate(companyBrachRequestDto);

            _logger.LogInformation("successfully updated  controller data   ..");
            return NoContent();

        }






        [HttpDelete("DeleteCompanyBranch")]
        public async Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId)
        {
            _logger.LogInformation("DeleteCompanyBranch in controller  with Request{GuidCompanyBranchId}", GuidCompanyBranchId);

            _logger.LogInformation(" _CompanyBranchService_BL.DeleteCompanyBranch start here..");
            var CompanyBranchToDelet = await _CompanyBranchService_BL.DeleteCompanyBranch(GuidCompanyBranchId);

            _logger.LogInformation("DeleteCompanyBranch in controller  with Response{CompanyBranchToDelet}", CompanyBranchToDelet);
            return CompanyBranchToDelet;

        }





        // company branch contact detAil





        [HttpPost("CreateCompanyBranchContactDetail")]
        public async Task<IActionResult> CreateCompanyBranchContactDetail([FromBody] CompanyBranchContactRequestDetailDto obj_CompanyBranchContactRequestDetailDto)
        {
            _logger.LogInformation("CreateCompanyBranchContactDetail in controller with Request{obj_CompanyBranchContactRequestDetailDto}", obj_CompanyBranchContactRequestDetailDto);
            if (obj_CompanyBranchContactRequestDetailDto == null || !ModelState.IsValid)
                return BadRequest();

            _logger.LogInformation("CompanyBranchService_BL.CreateCompanyBranchContactDetail start here..");
            var result = await _CompanyBranchService_BL.CreateCompanyBranchContactDetail(obj_CompanyBranchContactRequestDetailDto);


            if (!result.IsSuccessfulCompanyBranchDetailCreate)
            {
                _logger.LogInformation("failed {result.Errors}", result.Errors);
                return BadRequest(new CompanyBranchContactDetailResponseDto { Errors = result.Errors });
            }

            _logger.LogInformation("CreateCompanyBranchContactDetail in controller with Response{result}", result);

            return Ok(result);
            //return StatusCode(200);

        }



        [HttpGet("CompanyBranchContactDetailList")]
        public List<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailList()
        {

            _logger.LogInformation("CompanyBranchContactDetailList in controller start here..");

            var Results = _CompanyBranchService_BL.CompanyBranchContactDetailList();

            _logger.LogInformation("CompanyBranchContactDetailList in controller with Response{results}", Results);

            return Results;
        }



        [HttpGet("CompanyContactListByCompanyBranch")]
        public List<CompanyBranchContactRequestDetailDto> CompanyContactListByCompanyBranch(Guid CompanyBranchId)
        {
            _logger.LogInformation("CompanyBranchContactDetailList in controller start here..");

            var result = _CompanyBranchService_BL.CompanyContactListByCompanyBranch(CompanyBranchId);

            _logger.LogInformation("CompanyBranchContactDetailList in controller with Response{results}", result);

            return result;
        }





        [HttpGet("CompanyBranchContactDetailById")]
        public async Task<ActionResult<CompanyBranchContactRequestDetailDto>> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId)
        {
            _logger.LogInformation("CompanyBranchContactDetailById in controller start here..");
            var companyBranchContactRequestDetailDto = await _CompanyBranchService_BL.CompanyBranchContactDetailById(GuidCompanyBranchContactDetailsId);
            if (companyBranchContactRequestDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            _logger.LogInformation("CompanyBranchContactDetailById in controller with Response{results}", companyBranchContactRequestDetailDto);


            return (companyBranchContactRequestDetailDto);
        }



        [HttpPut("CompanyBranchContactDetailUpdate")]
        public async Task<ActionResult> CompanyBranchContactDetailUpdate(CompanyBranchContactRequestDetailDto  companyBranchContactRequestDetailDto)
        {
            _logger.LogInformation("CompanyBranchContactDetailUpdate in controller  start here with Request{CompanyBranchContactRequestDetailDto}", companyBranchContactRequestDetailDto);

            if (companyBranchContactRequestDetailDto.Id == null || companyBranchContactRequestDetailDto.CompanyBranchId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }


           var result =  await _CompanyBranchService_BL.CompanyBranchContactDetailUpdate(companyBranchContactRequestDetailDto);

            _logger.LogInformation("CompanyBranchContactDetailUpdate in controller  end here with response{result}", result);

            return Ok(result);
        }




        [HttpDelete("DeleteCompanyBranchContactDetail")]
        public async Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId)
        {

            _logger.LogInformation("DeleteCompanyBranchContactDetail in controller  start here with Request{GuidCompanyBranchContactDetailsId}", GuidCompanyBranchContactDetailsId);
            var CompanyBranchDetailToDelet = await _CompanyBranchService_BL.DeleteCompanyBranchContactDetail(GuidCompanyBranchContactDetailsId);


            _logger.LogInformation("DeleteCompanyBranchContactDetail in controller  end here with Request{CompanyBranchDetailToDelet}", CompanyBranchDetailToDelet);
            return CompanyBranchDetailToDelet;

        }

        //BranchAddress..........................x.............................x...............................x...................................x

        [HttpPost("CreateCompanyBranchAddress")]
        public async Task<IActionResult> CreateCompanyBranchAddress([FromBody] BranchAddressDetailDto obj_BranchAddressDetailDto)
        {
            _logger.LogInformation("CreateCompanyBranchAddress in controller start here with Request{BranchAddressDetailDto}", obj_BranchAddressDetailDto);
            if (obj_BranchAddressDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyBranchService_BL.CreateCompanyBranchAddress(obj_BranchAddressDetailDto);


            if (!result.IsSuccessfulCompanyBranchCreate)
            {
                _logger.LogInformation("failed to create data {Errors}", result.Errors);
                return BadRequest(new CompanyBranchResponseDto { Errors = result.Errors });
            }

            return Ok(result);
            //return StatusCode(200);

        }



        [HttpGet("CompanyBranchAddressList")]
        public List<BranchAddressDetailDto> CompanyBranchAddressList()
        {

            _logger.LogInformation("CompanyBranchAddressList in controller start here.");
            var result = _CompanyBranchService_BL.CompanyBranchAddressList();

            _logger.LogInformation("CompanyBranchAddressList in controller end  here with response{result}.", result);
            return result;
        }


        [HttpGet("CompanyBranchAddressListByBranchid")]
        public List<BranchAddressDetailFieldDto> CompanyBranchAddressListByBranchid(Guid BranchId)
        {
            _logger.LogInformation("CompanyBranchAddressListByBranchid in controller start here.");
            var result = _CompanyBranchService_BL.CompanyBranchAddressListByBranchid(BranchId);

            _logger.LogInformation("CompanyBranchAddressListByBranchid in controller end here.{result}" , result);

            return result;
        }





        [HttpGet("CompanyBranchAddressById")]
        public async Task<ActionResult<BranchAddressDetailDto>> CompanyBranchAddressById(Guid GuidBranchAddressId)
        {
            _logger.LogInformation("CompanyBranchAddressById in controller  start here.");
            var companyBrachRequestDto = await _CompanyBranchService_BL.CompanyBranchAddressById(GuidBranchAddressId);
            if (companyBrachRequestDto == null)
            {
                return NotFound("invalid Id");
            }

            _logger.LogInformation("CompanyBranchAddressById in controller  end here.{companyBrachRequestDto}", companyBrachRequestDto);

            return (companyBrachRequestDto);
        }



        [HttpPut("CompanyBranchAddressUpdate")]
        public async Task<ActionResult> CompanyBranchAddressUpdate([FromBody] BranchAddressDetailDto companyBrachRequestDto)
        {
            _logger.LogInformation("CompanyBranchAddressUpdate in controller start here.");
            if (companyBrachRequestDto.Id == null || companyBrachRequestDto.CompanyBranchId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            var result= await _CompanyBranchService_BL.CompanyBranchAddressUpdate(companyBrachRequestDto);
            return Ok(result);
            //return NoContent();
        }




        [HttpDelete("DeleteCompanyBranchAddress")]
        public async Task<bool> DeleteCompanyBranchAddress(Guid GuidBranchAddressId)
        {
            _logger.LogInformation("DeleteCompanyBranchAddress in controller start here..");
            var CompanyBranchToDelet = await _CompanyBranchService_BL.DeleteCompanyBranchAddress(GuidBranchAddressId);


            _logger.LogInformation("DeleteCompanyBranchAddress in controller end here with response{CompanyBranchToDelet}..", CompanyBranchToDelet);

            return CompanyBranchToDelet;

        }

    }



}

