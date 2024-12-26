using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyBranchController : ControllerBase
    {
        private readonly ICompanyBranchService_BL  _CompanyBranchService_BL;
        public CompanyBranchController(ICompanyBranchService_BL CompanyBranchService_BL)
        {
            _CompanyBranchService_BL = CompanyBranchService_BL;
        }


        /// <summary>
        /// this is controller
        /// </summary>
        /// <param name="obj_CompanyBrachRequestDto"></param>
        /// <returns></returns>
        [HttpPost("CreateCompanyBranch")]
        public async Task<IActionResult> CreateCompanyBranch([FromBody] CompanyBrachRequestDto obj_CompanyBrachRequestDto)
        {
            if (obj_CompanyBrachRequestDto == null ||   !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyBranchService_BL.CreateCompanyBranch(obj_CompanyBrachRequestDto);


            if (!result.IsSuccessfulCompanyBranchCreate)
            {

                return BadRequest(new CompanyBranchResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        [HttpGet("CompanyBranchList")]
        public List<CompanyBrachRequestDto> CompanyBranchList()
        {
            return _CompanyBranchService_BL.CompanyBranchList();
        }


        [HttpGet("CompanyBranchListByCompanyGuid")]
        public List<CompanyBrachFildResponseDto> CompanyBranchListByCompanyGuid(Guid CompanyId)
        {
            return _CompanyBranchService_BL.CompanyBranchListByCompanyGuid(CompanyId);
        }





        [HttpGet("CompanyBranchById")]
        public async Task<ActionResult<CompanyBrachRequestDto>> CompanyBranchById(Guid GuidCompanyBranchId)
        {
            var companyBrachRequestDto = await _CompanyBranchService_BL.CompanyBranchById(GuidCompanyBranchId);
            if (companyBrachRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (companyBrachRequestDto);
        }



        [HttpPut("CompanyBranchUpdate")]
        public async Task<ActionResult> CompanyBranchUpdate([FromBody] CompanyBrachRequestDto companyBrachRequestDto)
        {
            if (companyBrachRequestDto.Id == null || companyBrachRequestDto.CompanyId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _CompanyBranchService_BL.CompanyBranchUpdate(companyBrachRequestDto);
            return NoContent();
        }




        [HttpDelete("DeleteCompanyBranch")]
        public async Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId)
        {
            var CompanyBranchToDelet = await _CompanyBranchService_BL.DeleteCompanyBranch(GuidCompanyBranchId);

            return CompanyBranchToDelet;

        }





        // company branch contact detAil





        [HttpPost("CreateCompanyBranchContactDetail")]
        public async Task<IActionResult> CreateCompanyBranchContactDetail([FromBody] CompanyBranchContactRequestDetailDto obj_CompanyBranchContactRequestDetailDto)
        {
            if (obj_CompanyBranchContactRequestDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyBranchService_BL.CreateCompanyBranchContactDetail(obj_CompanyBranchContactRequestDetailDto);


            if (!result.IsSuccessfulCompanyBranchDetailCreate)
            {

                return BadRequest(new CompanyBranchContactDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        [HttpGet("CompanyBranchContactDetailList")]
        public List<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailList()
        {
            return _CompanyBranchService_BL.CompanyBranchContactDetailList();
        }



        [HttpGet("CompanyContactListByCompanyBranch")]
        public List<CompanyBranchContactRequestDetailDto> CompanyContactListByCompanyBranch(Guid CompanyBranchId)
        {
            return _CompanyBranchService_BL.CompanyContactListByCompanyBranch(CompanyBranchId);
        }





        [HttpGet("CompanyBranchContactDetailById")]
        public async Task<ActionResult<CompanyBranchContactRequestDetailDto>> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId)
        {
            var companyBranchContactRequestDetailDto = await _CompanyBranchService_BL.CompanyBranchContactDetailById(GuidCompanyBranchContactDetailsId);
            if (companyBranchContactRequestDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (companyBranchContactRequestDetailDto);
        }



        [HttpPut("CompanyBranchContactDetailUpdate")]
        public async Task<ActionResult> CompanyBranchContactDetailUpdate(CompanyBranchContactRequestDetailDto  companyBranchContactRequestDetailDto)
        {
            if (companyBranchContactRequestDetailDto.Id == null || companyBranchContactRequestDetailDto.CompanyBranchId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _CompanyBranchService_BL.CompanyBranchContactDetailUpdate(companyBranchContactRequestDetailDto);
            return NoContent();
        }




        [HttpDelete("DeleteCompanyBranchContactDetail")]
        public async Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId)
        {
            var CompanyBranchDetailToDelet = await _CompanyBranchService_BL.DeleteCompanyBranchContactDetail(GuidCompanyBranchContactDetailsId);

            return CompanyBranchDetailToDelet;

        }

        //BranchAddress..........................x.............................x...............................x...................................x

        [HttpPost("CreateCompanyBranchAddress")]
        public async Task<IActionResult> CreateCompanyBranchAddress([FromBody] BranchAddressDetailDto obj_BranchAddressDetailDto)
        {
            if (obj_BranchAddressDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyBranchService_BL.CreateCompanyBranchAddress(obj_BranchAddressDetailDto);


            if (!result.IsSuccessfulCompanyBranchCreate)
            {

                return BadRequest(new CompanyBranchResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        [HttpGet("CompanyBranchAddressList")]
        public List<BranchAddressDetailDto> CompanyBranchAddressList()
        {
            return _CompanyBranchService_BL.CompanyBranchAddressList();
        }


        [HttpGet("CompanyBranchAddressListByBranchid")]
        public List<BranchAddressDetailFieldDto> CompanyBranchAddressListByBranchid(Guid BranchId)
        {
            return _CompanyBranchService_BL.CompanyBranchAddressListByBranchid(BranchId);
        }





        [HttpGet("CompanyBranchAddressById")]
        public async Task<ActionResult<BranchAddressDetailDto>> CompanyBranchAddressById(Guid GuidBranchAddressId)
        {
            var companyBrachRequestDto = await _CompanyBranchService_BL.CompanyBranchAddressById(GuidBranchAddressId);
            if (companyBrachRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (companyBrachRequestDto);
        }



        [HttpPut("CompanyBranchAddressUpdate")]
        public async Task<ActionResult> CompanyBranchAddressUpdate([FromBody] BranchAddressDetailDto companyBrachRequestDto)
        {
            if (companyBrachRequestDto.BranchAddressDetailId == null || companyBrachRequestDto.CompanyBranchId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _CompanyBranchService_BL.CompanyBranchAddressUpdate(companyBrachRequestDto);
            return NoContent();
        }




        [HttpDelete("DeleteCompanyBranchAddress")]
        public async Task<bool> DeleteCompanyBranchAddress(Guid GuidBranchAddressId)
        {
            var CompanyBranchToDelet = await _CompanyBranchService_BL.DeleteCompanyBranchAddress(GuidBranchAddressId);

            return CompanyBranchToDelet;

        }

    }



}

